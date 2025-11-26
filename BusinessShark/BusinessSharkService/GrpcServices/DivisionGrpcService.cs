using BusinessSharkService.Handlers.Divisions;
using BusinessSharkShared;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace BusinessSharkService.GrpcServices
{
    [Authorize]
    public class DivisionGrpcService(ILogger<ProductDefinitionGrpcService> logger, SawmillHandler sawmillHandler) : DivisionService.DivisionServiceBase
    {
        private readonly ILogger<ProductDefinitionGrpcService> _logger = logger;

        public override async Task<DivisionSyncResponse> Sync(DivisionSyncRequest request, ServerCallContext context)
        {
            // Sawmills
            var sawmills = await sawmillHandler.LoadListAsync(request.CompanyId, request.Timestamp.ToDateTime());
            var response = new DivisionSyncResponse();
            if (sawmills.Any())
            {
                response.Divisions.AddRange(sawmills.ConvertAll(s => new DivisionsGrpc
                {
                    DivisionId = s.DivisionId,
                    Name = s.Name,
                    Type = (int)DivisionType.Sawmill,
                    City = s.City != null ? s.City.Name : string.Empty,
                    DivisionSizeId = s.DivisionSizeId,
                    CountryCode = s.City != null ? s.City.Country.Code : string.Empty,
                    ProductDefinitionId = s.ProductDefinitionId,
                    VolumeCapacity = s.DivisionSize?.Size ?? 0,
                    ResourceDepositQuality = s.ResourceDepositQuality,
                    RawMaterialReserves = s.RawMaterialReserves,
                    TechLevel = s.TechLevel,
                    PlantingCosts = s.PlantingCosts,
                    QualityBonus = s.QualityBonus,
                    QuantityBonus = s.QuantityBonus,
                    CompanyId = request.CompanyId,
                    Description = s.Description,
                    RentalCost = s.RentalCost
                }));

                response.UpdatedAt = Timestamp.FromDateTime(sawmills.Max(p => p.UpdatedAt));
            }

            return response;
        }

        public override async Task<DivisionUpdateResponse> Update(DivisionUpdateRequest request, ServerCallContext context)
        {
            var response = new DivisionUpdateResponse
            {
                // We can use any division handler here as they all share the same update method
                Success = await sawmillHandler.UpdateDivisionAsync(request.DivisionId, request.DivisionSizeId, request.Name,
                    request.Description)
            };

            return response;
        }
    }
}
