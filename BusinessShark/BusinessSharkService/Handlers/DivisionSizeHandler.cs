using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkShared;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class DivisionSizeHandler(DataContext dbContext) : IUpdatedEntity
    {
        public async Task<List<DivisionSize>> LoadAsync(DateTime timestamp)
        {
            return await dbContext.DivisionSizes
                .Where(ds => ds.UpdatedAt > timestamp)
                .ToListAsync();
        }

        public async Task<Tuple<string, DateTime>> GetLastUpdatedDateAsync()
        {
            var maxDate = await dbContext.DivisionSizes.MaxAsync(ds => ds.UpdatedAt);
            return new Tuple<string, DateTime>(EntityNames.DivisionSize, maxDate);
        }   
    }
}
