using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync.Interfaces;
using BusinessSharkService;
using BusinessSharkShared;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;

namespace BusinessSharkClient.Data.Sync
{
    public class CountrySyncHandler(
        ILocalRepository<CountryEntity> repo,
        DataStateRepository repoDataState,
        CountryService.CountryServiceClient remote,
        ILogger<CountrySyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<CountryEntity>
    {
        public override string EntityName => EntityNames.Country;
        public SyncPriority Priority { get; } = SyncPriority.Critical;

        public Task<bool> PushAsync(CancellationToken token = default)
        {
            return Task.FromResult(true);
        }

        public async Task<bool> PullAsync(int companyId, DateTime? lastSyncFromServer, CancellationToken token = default)
        {
            // Get lastSync from DataState
            var lastSync = await GetLastSyncAsync();
            if (lastSyncFromServer != null && lastSync != null && lastSyncFromServer <= lastSync)
            {
                return true;
            }

            CountrySyncResponse? pull;
            try
            {
                pull = await remote.SyncAsync(new CountrySyncRequest()
                {
                    Timestamp = lastSync != null
                        ? Timestamp.FromDateTime(lastSync.Value)
                        : Timestamp.FromDateTime(DateTime.MinValue.ToUniversalTime())
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Pull failed for {Entity}", EntityName);
                return false;
            }

            if (!pull.Countries.Any()) return false;

            try
            {
                // apply updated/inserted
                var upserts = pull.Countries.Select(c => new CountryEntity
                {
                    Id = c.CountryId,
                    Code = c.Code,
                    Name = c.Name,
                    IsDeleted = false,
                    IsDirty = false,
                });

                await repo.UpsertRangeAsync(upserts, token);

                // Add second to be sure we don't pull the same records again
                await SetLastSyncAsync(pull.UpdatedAt.ToDateTime().AddSeconds(1));
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Pull failed for {Entity}", EntityName);
                return false;
            }
        }
    }
}
