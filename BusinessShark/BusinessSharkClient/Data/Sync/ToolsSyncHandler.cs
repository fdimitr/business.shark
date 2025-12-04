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
    public class ToolsSyncHandler(
        ILocalRepository<ToolsEntity> repo,
        DataStateRepository repoDataState,
        ToolsService.ToolsServiceClient remote,
        ILogger<ToolsSyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<ToolsEntity>
    {
        public SyncPriority Priority { get; } = SyncPriority.High;
        public override string EntityName => EntityNames.Tools;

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

            ToolsSyncResponse? pull;
            try
            {
                pull = await remote.SyncAsync(new ToolsSyncRequest
                {
                    CompanyId = companyId,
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

            if (!pull.Tools.Any()) return false;

            try
            {
                // apply updated/inserted
                var upserts = pull.Tools.Select(t => new ToolsEntity
                {
                    Id = t.ToolsId,
                    IsDeleted = false,
                    IsDirty = false,
                    Quantity = t.Quantity,
                    DivisionId = t.DivisionId,
                    Efficiency = t.Efficiency,
                    MaintenanceCosts = t.MaintenanceCosts,
                    MaxQuantity = t.MaxQuantity,
                    TechLevel = t.TechLevel,
                    Wear = t.Wear,
                    WarrantyDays = t.WarrantyDays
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
