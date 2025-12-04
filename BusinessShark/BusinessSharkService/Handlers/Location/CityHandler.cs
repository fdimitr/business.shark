using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Location;
using BusinessSharkService.Handlers.Divisions;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkShared;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers.Location
{
    public class CityHandler : IUpdatedEntity
    {
        private readonly DataContext _dataContext;

        public CityHandler(DataContext dataContext, DistributionCenterHandler storageHandler)
        {
            _dataContext = dataContext;
        }

        public async Task<List<City>> LoadAsync(DateTime updatedAt)
        {
            return await _dataContext.Cities
                .Where(c => c.UpdatedAt > updatedAt)
                .ToListAsync();
        }

        public async Task StartCalculation(CancellationToken stoppingToken, City city)
        {
            await Task.CompletedTask;
        }

        public async Task<Tuple<string, DateTime>> GetLastUpdatedDateAsync()
        {
            var maxDate = await _dataContext.Cities.MaxAsync(c => c.UpdatedAt);
            return new Tuple<string, DateTime>(EntityNames.City, maxDate);
        }
    }
}
