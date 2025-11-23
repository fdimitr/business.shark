using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync.Interfaces;
using BusinessSharkService;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;

namespace BusinessSharkClient.Data.Sync
{
    public class DivisionSyncHandler(ILocalRepository<DivisionEntity> repo,
        DataStateRepository repoDataState,
        DivisionService.DivisionServiceClient remote,
        ILogger<DivisionSyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<DivisionEntity>
    {
        public override string EntityName => "Divisions";
        public SyncPriority Priority => SyncPriority.High;

        public Task<bool> PushAsync(CancellationToken token = default)
        {
            // Divisions is not pushed from client to server
            return Task.FromResult(true);
        }

        public async Task<bool> PullAsync(int companyId, CancellationToken token = default)
        {
            // Get lastSync from DataState
            var lastSync = await GetLastSyncAsync();

            var pull = await remote.SyncAsync(new DivisionSyncRequest
            {
                CompanyId = companyId,
                Timestamp = lastSync != null
                    ? Timestamp.FromDateTime(lastSync.Value)
                    : Timestamp.FromDateTime(DateTime.MinValue.ToUniversalTime())
            });

            if (!pull.Divisions.Any()) return false;

            try
            {
                var upserts = pull.Divisions.Select(s => new DivisionEntity
                {
                    Id = s.DivisionId,
                    Name = s.Name,
                    CountryCode = s.CountryCode,
                    City = s.City,
                    CompanyId = companyId,
                    ProductDefinitionId = s.ProductDefinitionId,
                    VolumeCapacity = s.VolumeCapacity,
                    Description = s.Description,
                    ResourceDepositQuality = s.ResourceDepositQuality,
                    RawMaterialReserves = s.RawMaterialReserves,
                    TechLevel = s.TechLevel,
                    PlantingCosts = s.PlantingCosts,
                    RentalCost = s.RentalCost,
                    QuantityBonus = s.QuantityBonus,
                    QualityBonus = s.QualityBonus
                });

                await repo.UpsertRangeAsync(upserts, token);
                await SetLastSyncAsync(pull.UpdatedAt.ToDateTime());
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Pull failed for {Entity}", EntityName);
                return false;
            }
        }
    }
}
