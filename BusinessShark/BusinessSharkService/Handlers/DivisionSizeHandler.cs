using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class DivisionSizeHandler(DataContext dbContext)
    {
        public async Task<List<DivisionSize>> LoadAsync(DateTime timestamp)
        {
            return await dbContext.DivisionSizes
                .Where(ds => ds.UpdatedAt > timestamp)
                .ToListAsync();
        }
    }
}
