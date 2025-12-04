using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Player;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class PlayerHandler(DataContext dbContext)
    {
        public async Task<Player?> GetByLoginAsync(string login)
        {
            if (string.IsNullOrEmpty(login))
            { 
                throw new ArgumentException("Login cannot be null or empty", nameof(login));
            }

            return await dbContext.Players.AsNoTracking().FirstOrDefaultAsync(p => p.Login.ToLower() == login.ToLower());
        }
    }
}
