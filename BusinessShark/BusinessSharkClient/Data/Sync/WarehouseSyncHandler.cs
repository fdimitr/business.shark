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
    public class WarehouseSyncHandler(
        ILocalRepository<WarehouseEntity> repoWarehouse,
        ILocalRepository<ProductWarehouseEntity> repoProd,
        DataStateRepository repoDataState,
        DivisionWarehouseService.DivisionWarehouseServiceClient remote,
        ILogger<WarehouseSyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<WarehouseEntity>
    {
        public SyncPriority Priority { get; } = SyncPriority.Normal;
        public override string EntityName => EntityNames.Warehouse;

        public async Task<bool> PushAsync(CancellationToken token = default)
        {
            var result = false;
            var changes = await repoProd.GetDirtyAsync();
            var warehouses = changes.GroupBy(c => c.WarehouseId);
            foreach (var wh in warehouses)
            {
                var request = new DivisionWarehouseUpdateRequest { DivisionWarehouseId = wh.Key };
                foreach (var product in wh)
                {
                    request.Products.Add(new DivisionWarehouseUpdateProductsGrpc()
                    {
                        WarehouseProductId = product.Id,
                        SalesPrice = product.SalesPrice,
                        SalesLimit = product.SalesLimit,
                        AvailableForSale = product.AvailableForSale
                    });
                }
                // send changes to server
                result &= (await remote.UpdateAsync(request)).Success;
            }

            // mark changes as clean (not dirty)
            if (result) await repoProd.MarkCleanAsync(changes, CancellationToken.None);

            return result;
        }

        public async Task<bool> PullAsync(int companyId, DateTime? lastSyncFromServer, CancellationToken token = default)
        {
            // Get lastSync from DataState
            var lastSync = await GetLastSyncAsync();
            if (lastSyncFromServer != null && lastSync != null && lastSyncFromServer <= lastSync)
            {
                return true;
            }

            var pull = await remote.SyncAsync(new DivisionWarehouseRequest
            {
                CompanyId = companyId,
                Timestamp = lastSync != null
                    ? Timestamp.FromDateTime(lastSync.Value)
                    : Timestamp.FromDateTime(DateTime.MinValue.ToUniversalTime())
            });

            if (!pull.DivisionWarehouses.Any()) return false;

            try
            {
                // apply updated/inserted
                var upserts = pull.DivisionWarehouses.Select(d => new WarehouseEntity
                {
                    Id = d.DivisionWarehouseId,
                    WarehouseCapacity = d.WarehouseCapacity,
                    DivisionId = d.DivisionId,
                    Type = (WarehouseType)d.WarehouseType,
                    Products = d.Products.Select(p => new ProductWarehouseEntity
                    {
                        Id = p.WarehouseProductId,
                        ProductDefinitionId = p.ProductDefinitionId,
                        WarehouseId = d.DivisionWarehouseId,
                        Quantity = p.Quantity,
                        Quality = p.Quality,
                        CostPrice = p.CostPrice,
                        SalesPrice = p.SalesPrice,
                        SalesLimit = p.SalesLimit,
                        AvailableForSale = p.AvailableForSale
                    }).ToList()
                }).ToList();

                var maxUpdatedAt = pull.DivisionWarehouses.Max(x => x.UpdatedAt);
                await repoWarehouse.UpsertRangeAsync(upserts, token);

                // Add second to be sure we don't pull the same records again
                await SetLastSyncAsync(maxUpdatedAt != null? maxUpdatedAt.ToDateTime().AddSeconds(1) : DateTime.UtcNow);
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
