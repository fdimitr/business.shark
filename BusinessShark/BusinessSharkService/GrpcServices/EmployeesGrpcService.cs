using BusinessSharkService.Handlers;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace BusinessSharkService.GrpcServices
{
    [Authorize]
    public class EmployeesGrpcService(
        ILogger<EmployeesGrpcService> logger, EmployeesHandler employeesHandler) : EmployeesService.EmployeesServiceBase
    {
        public override async Task<EmployeesSyncResponse> Sync(EmployeesSyncRequest request, ServerCallContext context)
        {
            var employees = await employeesHandler.LoadAsync(request.CompanyId, request.Timestamp.ToDateTime());

            var response = new EmployeesSyncResponse();
            if (employees.Any())
            {
                response.Employees.AddRange(employees.ConvertAll(e=> new EmployeesGrpc
                {
                    DivisionId = e.DivisionId,
                    EmployeesId = e.EmployeesId,
                    TotalQuantity = e.TotalQuantity,
                    SkillLevel = e.SkillLevel,
                    Qualification = e.Qualification,
                    Salary = e.SalaryPerEmployee,
                    TrainingDays = e.TrainingDays,
                    TrainingCostPerDay = e.TrainingCostPerDay
                }));
                response.UpdatedAt = Timestamp.FromDateTime(employees.Max(e=>e.UpdatedAt));
            }

            return response;
        }

        public override async Task<UpdateSyncResponse> Update(EmployeesUpdateSyncRequest request, ServerCallContext context)
        {
            var response = new UpdateSyncResponse
            {
                // We can use any division handler here as they all share the same update method
                Success = await employeesHandler.UpdateAsync(request.EmployeesId, request.TotalQuantity, request.Salary,
                    request.TrainingDays, request.TrainingCostPerDay, request.SkillLevel)
            };

            return response;
        }
    }
}
