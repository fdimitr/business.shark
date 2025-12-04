using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Player;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class CompanyHandler(DataContext dbContext)
    {
        public async Task<Company?> GetByPlayer(int playerId)
        {
            return await dbContext.Companies.AsNoTracking().FirstOrDefaultAsync(c=>c.PlayerId == playerId);
        }
    }
}
