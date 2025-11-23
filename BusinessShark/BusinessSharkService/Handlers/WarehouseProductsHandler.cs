using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Items;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class WarehouseProductsHandler(DataContext dbContext)
    {
        public async Task<List<WarehouseProduct>> LoadAsync(int companyId, DateTime updatedAt)
        {
            var query = from wp in dbContext.WarehouseProducts
                        join wd in dbContext.Warehouses on wp.WarehouseId equals wd.WarehouseId
                        join dv in dbContext.Divisions on wd.DivisionId equals dv.DivisionId
                        where dv.CompanyId == companyId && wp.UpdatedAt > updatedAt
                        select wp;
            return await query.ToListAsync();
        }

        public async Task<List<WarehouseProduct>> GetByWarehouseAsync(int warehouseId)
        {
            return await dbContext.WarehouseProducts.AsNoTracking().Where(wp=>wp.WarehouseId == warehouseId).ToListAsync();
        }

        public async Task<bool> UpdateProductAsync(int productWarehouseProductId, int productSalesLimit, double productSalesPrice, bool productAvailableForSale)
        {
            var product = await dbContext.WarehouseProducts.FindAsync(productWarehouseProductId);
            if (product == null) return false;

            product.SalesLimit = productSalesLimit;
            product.SalesPrice = productSalesPrice;
            product.AvailableForSale = productAvailableForSale;
            product.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
