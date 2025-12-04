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
    public class ProductDefinitionSyncHandler(
        ILocalRepository<ProductDefinitionEntity> repoProd,
        DataStateRepository repoDataState,
        ProductDefinitionService.ProductDefinitionServiceClient remote,
        ILogger<ProductDefinitionSyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<ProductDefinitionEntity>
    {
        public override string EntityName => EntityNames.ProductDefinition;
        public SyncPriority Priority => SyncPriority.Critical;

        public Task<bool> PushAsync(CancellationToken token = default)
        {
            // ProductDefinition is not pushed from client to server
            return Task.FromResult(true);
        }

        public async Task<bool> PullAsync(int companyId, DateTime? lastSyncFromServer,CancellationToken token = default)
        {
            // Get lastSync from DataState
            var lastSync = await GetLastSyncAsync();
            if (lastSyncFromServer != null && lastSync != null && lastSyncFromServer <= lastSync)
            {
                return true;
            }

            var pull = await remote.SyncAsync(new ProductDefinitionRequest
            {
                Timestamp = lastSync != null
                    ? Timestamp.FromDateTime(lastSync.Value)
                    : Timestamp.FromDateTime(DateTime.MinValue.ToUniversalTime())
            });

            if (!pull.ProductDefinitions.Any()) return false;

            try
            {
                // apply updated/inserted
                var upserts = pull.ProductDefinitions.Select(u => new ProductDefinitionEntity
                {
                    Id = u.ProductDefinitionId,
                    Name = u.Name,
                    IsDeleted = false,
                    IsDirty = false,
                    ProductCategoryId = u.ProductCategoryId,
                    Volume = u.Volume,
                    BaseProductionCount = u.BaseProductionCount,
                    BaseProductionPrice = u.BaseProductionPrice,
                    TechImpactQuality = u.TechImpactQuality,
                    ToolImpactQuality = u.ToolImpactQuality,
                    WorkerImpactQuality = u.WorkerImpactQuality,
                    TechImpactQuantity = u.TechImpactQuantity,
                    ToolImpactQuantity = u.ToolImpactQuantity,
                    WorkerImpactQuantity = u.WorkerImpactQuantity,
                    DeliveryPrice = u.DeliveryPrice,
                    Image = u.Image.ToByteArray(),
                    ComponentUnits = u.ComponentUnits.Select(cuGrpc => new ComponentUnitEntity
                    {
                        ProductDefinitionId = u.ProductDefinitionId,
                        Id = cuGrpc.ComponentDefinitionId,
                        ProductionQuantity = cuGrpc.ProductionQuantity,
                        QualityImpact = cuGrpc.QualityImpact
                    }).ToList()
                }).ToList();

                await repoProd.UpsertRangeAsync(upserts, token);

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
