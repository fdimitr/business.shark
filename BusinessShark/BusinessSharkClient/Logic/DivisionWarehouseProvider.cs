using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync;
using BusinessSharkClient.Logic.Models;
using BusinessSharkService;
using BusinessSharkShared;
using CommunityToolkit.Maui.Core.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkClient.Logic
{
    public class DivisionWarehouseProvider(ILocalRepository<WarehouseEntity> repo, ILocalRepository<ProductWarehouseEntity> repoProd, WarehouseSyncHandler syncHandler)
    {
        public async Task<DivisionWarehouseModel> GetDivisionWarehouseAsync(int divisionId, WarehouseType warehouseType)
        {
            var warehouse = await repo.Query().Where(x => x.DivisionId == divisionId && x.Type == warehouseType).FirstOrDefaultAsync() ?? new WarehouseEntity();
            var products = await repoProd.Query().Where(x => x.WarehouseId == warehouse.Id).ToListAsync();
            var result = new DivisionWarehouseModel
            {
                DivisionId = divisionId,
                DivisionWarehouseId = warehouse.Id,
                WarehouseCapacity = warehouse.WarehouseCapacity,
                Products =  products.Select(p => new WarehouseProductModel
                {
                    WarehouseProductId = p.Id,
                    ProductDefinitionId = p.ProductDefinitionId,
                    Quantity = p.Quantity,
                    Quality = p.Quality,
                    CostPrice = p.CostPrice,
                    SalesPrice = p.SalesPrice,
                    SalesLimit = p.SalesLimit,
                    AvailableForSale = p.AvailableForSale
                }).ToObservableCollection()
            };

            foreach (var p in result.Products)
            {
                p.MarkAsInitialized();
            }

            return result;
        }

        public async Task<DivisionWarehouseUpdateResponse> UpdatedDivisionWarehouseAsync(DivisionWarehouseModel divisionWarehouseModel)
        {
            foreach (var product in divisionWarehouseModel.Products)
            {
                if (product.IsChanged)
                {
                    var existingProduct = await repoProd.GetByIdAsync(product.WarehouseProductId);
                    if (existingProduct != null)
                    {
                        existingProduct.SalesPrice = product.SalesPrice;
                        existingProduct.SalesLimit = product.SalesLimit;
                        existingProduct.AvailableForSale = product.AvailableForSale;
                        existingProduct.IsDirty = true;
                        await repoProd.UpsertAsync(existingProduct, CancellationToken.None);
                    }
                }
            }

            // Sync the changes with the server
            await Task.Run(async () => await syncHandler.PushAsync(CancellationToken.None));

            return new DivisionWarehouseUpdateResponse { Success = true, Message = "Update successful" };
        }

        public async Task<bool> UpdatedCapacityAsync(int divisionId, int sizeWarehouseVolume)
        {
            var warehouses = await repo.Query().Where(x => x.DivisionId == divisionId ).ToListAsync();
            foreach (var warehouse in warehouses)
            {
                warehouse.WarehouseCapacity = sizeWarehouseVolume;
                await repo.UpsertAsync(warehouse, CancellationToken.None);
            }
            return true;
        }
    }
}
