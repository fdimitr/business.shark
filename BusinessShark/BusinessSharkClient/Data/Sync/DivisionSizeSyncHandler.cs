using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync.Interfaces;
using BusinessSharkService;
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
        public override string EntityName => "DivisionSize";
        public SyncPriority Priority => SyncPriority.Critical;

        public Task<bool> PushAsync(CancellationToken token = default)
        {
            return Task.FromResult(true);
        }

        public async Task<bool> PullAsync(int companyId, CancellationToken token = default)
        {
            // Get lastSync from DataState
            var lastSync = await GetLastSyncAsync();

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

                await SetLastSyncAsync(pull.UpdatedAt.ToDateTime());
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
