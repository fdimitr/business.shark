using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Items;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkShared;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class ProductDefinitionHandler(DataContext dbContext) : IUpdatedEntity
    {
        public async Task<List<ProductDefinition>> PreloadProductDefinitionsAsync(DateTime updatedAt)
        {
            var productDefinitions = await dbContext.ProductDefinitions
                .Where(pd => pd.UpdatedAt > updatedAt)
                .Include(p=>p.ComponentUnits)
                .AsNoTracking()
                .ToListAsync();
            return productDefinitions;
        }

        public async Task<Tuple<string, DateTime>> GetLastUpdatedDateAsync()
        {
            var lastUpdated = await dbContext.ProductDefinitions.MaxAsync(pd => pd.UpdatedAt);
            return new Tuple<string, DateTime>(EntityNames.ProductDefinition, lastUpdated);
        }
    }
}
