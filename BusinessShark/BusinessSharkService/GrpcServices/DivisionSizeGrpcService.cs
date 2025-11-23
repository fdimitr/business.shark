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

        public override async Task<DivisionSizeResponse> Load(DivisionSizeRequest request, Grpc.Core.ServerCallContext context)
        {
            var divisionSizes = await divisionSizeHandler.GetDivisionSizesAsync(request.DivisionTypeId);
            var result = new DivisionSizeResponse();
            result.Sizes.AddRange(divisionSizes.ConvertAll(ds => new DivisionSizeGrpc
            {
                DivisionSizeId = ds.DivisionSizeId,
                Size = ds.Size,
                ConstructionCost = ds.ConstructionCost,
                MaxEmployees = ds.MaxEmployeesQuantity,
                MaxTools = ds.MaxToolsQuantity,
                WarehouseVolume = ds.WarehouseVolume
            }));
            return result;
        }
    }
}
