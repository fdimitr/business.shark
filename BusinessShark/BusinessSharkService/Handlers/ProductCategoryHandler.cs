using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Items;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkShared;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class ProductCategoryHandler(DataContext dbContext) : IUpdatedEntity
    {
        public async Task<List<ProductCategory>> LoadAsync(DateTime timeStamp)
        {
            return await dbContext.Categories.Where(c=>c.UpdatedAt > timeStamp).AsNoTracking().ToListAsync();
        }

        public async Task<Tuple<string, DateTime>> GetLastUpdatedDateAsync()
        {
            var lastUpdated = await dbContext.Categories.MaxAsync(c => c.UpdatedAt);
            return new Tuple<string, DateTime>(EntityNames.ProductCategory, lastUpdated);
        }
    }
}
