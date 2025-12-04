using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync.Interfaces;
using BusinessSharkService;
using BusinessSharkShared;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;

namespace BusinessSharkClient.Data.Sync
{
    public class DivisionSyncHandler(ILocalRepository<DivisionEntity> repo,
        DataStateRepository repoDataState,
        DivisionService.DivisionServiceClient remote,
        ILogger<DivisionSyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<DivisionEntity>
    {
        public override string EntityName => EntityNames.Division;
        public SyncPriority Priority => SyncPriority.High;

        public async Task<bool> PushAsync(CancellationToken token = default)
        {
            var result = false;
            var changes = await repo.GetDirtyAsync();
            foreach (var division in changes)
            {
                result &= (await remote.UpdateAsync(new DivisionUpdateRequest
                {
                    DivisionId = division.Id,
                    Name = division.Name,
                    DivisionSizeId = division.DivisionSizeId,
                    Description = division.Description
                })).Success;
            }

            // mark changes as clean (not dirty)
            if (result) await repo.MarkCleanAsync(changes, CancellationToken.None);

            return result;
        }

        public async Task<bool> PullAsync(int companyId, DateTime? lastSyncFromServer, CancellationToken token = default)
        {
            // Get lastSync from DataState
            var lastSync = await GetLastSyncAsync();
            if (lastSyncFromServer != null && lastSync != null && lastSyncFromServer <= lastSync)
            {
                return true;
            }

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
                    DivisionSizeId = s.DivisionSizeId,
                    CountryCode = s.CountryCode,
                    City = s.City,
                    CompanyId = companyId,
                    ProductDefinitionId = s.ProductDefinitionId,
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

                // Add second to be sure we don't pull the same records again
                await SetLastSyncAsync(pull.UpdatedAt.ToDateTime().AddSeconds(1));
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
