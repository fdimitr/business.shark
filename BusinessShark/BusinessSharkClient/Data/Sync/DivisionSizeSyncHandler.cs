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
    public class DivisionSizeSyncHandler(
        ILocalRepository<DivisionSizeEntity> repo,
        DataStateRepository repoDataState,
        DivisionSizeService.DivisionSizeServiceClient remote,
        ILogger<DivisionSizeSyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<DivisionSizeEntity>
    {
        public override string EntityName => EntityNames.DivisionSize;
        public SyncPriority Priority => SyncPriority.Critical;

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

            DivisionSizeResponse? pull;
            try
            {
                pull = await remote.SyncAsync(new DivisionSizeRequest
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

            if (!pull.Sizes.Any()) return false;

            try
            {
                // apply updated/inserted
                var upserts = pull.Sizes.Select(c => new DivisionSizeEntity
                {
                    Id = c.DivisionSizeId,
                    DivisionTypeId = c.DivisionTypeId,
                    Size = c.Size,
                    ConstructionCost = c.ConstructionCost,
                    MaxEmployeesQuantity = c.MaxEmployees,
                    MaxToolsQuantity = c.MaxTools,
                    WarehouseVolume = c.WarehouseVolume,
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
