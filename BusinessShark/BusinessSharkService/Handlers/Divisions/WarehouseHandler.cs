using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Divisions;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers.Divisions
{
    public class WarehouseHandler(DataContext dbContext)
    {
        public async Task<List<Warehouse>> LoadAsync(int companyId, DateTime timestamp)
        {
            var query = from warehouse in dbContext.Warehouses
                        join division in dbContext.Divisions on warehouse.DivisionId equals division.DivisionId
                        where division.CompanyId == companyId && warehouse.UpdatedAt > timestamp
                        select warehouse;
            return await query.AsNoTracking().ToListAsync();
        }
    }
}