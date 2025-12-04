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
    public class EmployeesSyncHandler(
        ILocalRepository<EmployeesEntity> repo,
        DataStateRepository repoDataState,
        EmployeesService.EmployeesServiceClient remote,
        ILogger<EmployeesSyncHandler> logger) : BaseSyncHandler(repoDataState), ISyncHandler<EmployeesEntity>
    {
        public SyncPriority Priority { get; } = SyncPriority.High;
        public override string EntityName => EntityNames.Employee;

        public async Task<bool> PushAsync(CancellationToken token = default)
        {
            var result = false;
            var changes = await repo.GetDirtyAsync();
            foreach (var employees in changes)
            {
                result &= (await remote.UpdateAsync(new EmployeesUpdateSyncRequest
                {
                    EmployeesId = employees.Id,
                    TotalQuantity = employees.TotalQuantity,
                    Salary = employees.Salary,
                    TrainingDays = employees.TrainingDays,
                    TrainingCostPerDay = employees.TrainingCostPerDay,
                    SkillLevel = employees.SkillLevel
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

            EmployeesSyncResponse? pull;
            try
            {
                pull = await remote.SyncAsync(new EmployeesSyncRequest
                {
                    CompanyId = companyId,
                    Timestamp = lastSync != null
                        ? Timestamp.FromDateTime(lastSync.Value)
                        : Timestamp.FromDateTime(DateTime.MinValue.ToUniversalTime())
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Pull failed for {Entity}", EntityName);
                return false;
            }

            if (!pull.Employees.Any()) return false;
            try
            {
                // apply updated/inserted
                var upserts = pull.Employees.Select(e => new EmployeesEntity
                {
                    Id = e.EmployeesId,
                    IsDeleted = false,
                    IsDirty = false,
                    DivisionId = e.DivisionId,
                    Salary = e.Salary,
                    SkillLevel = e.SkillLevel,
                    Qualification = e.Qualification,
                    TotalQuantity = e.TotalQuantity,
                    TrainingCostPerDay = e.TrainingCostPerDay,
                    TrainingDays = e.TrainingDays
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
