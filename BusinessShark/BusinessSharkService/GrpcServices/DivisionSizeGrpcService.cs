using BusinessSharkService.Handlers;
using Microsoft.AspNetCore.Authorization;

namespace BusinessSharkService.GrpcServices
{
    [Authorize]
    public class DivisionSizeGrpcService(
        ILogger<DivisionSizeGrpcService> logger,
        DivisionSizeHandler divisionSizeHandler) : DivisionSizeService.DivisionSizeServiceBase
    {
        private readonly ILogger<DivisionSizeGrpcService> _logger = logger;

        public override async Task<DivisionSizeResponse> Sync(DivisionSizeRequest request, Grpc.Core.ServerCallContext context)
        {
            var divisionSizes = await divisionSizeHandler.LoadAsync(request.Timestamp.ToDateTime());
            var response = new DivisionSizeResponse();
            if (divisionSizes.Any())
            {
                response.Sizes.AddRange(divisionSizes.ConvertAll(ds => new DivisionSizeGrpc
                {
                    DivisionSizeId = ds.DivisionSizeId,
                    DivisionTypeId = ds.DivisionTypeId,
                    Size = ds.Size,
                    ConstructionCost = ds.ConstructionCost,
                    MaxEmployees = ds.MaxEmployeesQuantity,
                    MaxTools = ds.MaxToolsQuantity,
                    WarehouseVolume = ds.WarehouseVolume
                }));
                response.UpdatedAt =
                    Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(divisionSizes.Max(c => c.UpdatedAt));

            }
            return response;
        }
    }
}
