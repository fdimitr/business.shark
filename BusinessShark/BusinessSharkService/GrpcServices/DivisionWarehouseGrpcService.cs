using BusinessSharkService.Handlers;
using BusinessSharkService.Handlers.Divisions;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace BusinessSharkService.GrpcServices
{
    [Authorize]
    public class DivisionWarehouseGrpcService(
        ILogger<DivisionWarehouseGrpcService> logger,
        WarehouseHandler warehouseHandler,
        WarehouseProductsHandler warehouseProductsHandler) : DivisionWarehouseService.DivisionWarehouseServiceBase
    {
        private readonly ILogger<DivisionWarehouseGrpcService> _logger = logger;

        public override async Task<DivisionWarehouseResponse> Sync(DivisionWarehouseRequest request, ServerCallContext context)
        {
            var result = new DivisionWarehouseResponse();
            var warehouses = await warehouseHandler.LoadAsync(request.CompanyId, request.Timestamp.ToDateTime());
            if (warehouses.Any())
            {
                foreach (var warehouse in warehouses)
                {
                    var grpcWarehouse = new DivisionWarehouseGrpc
                    {
                        DivisionWarehouseId = warehouse.WarehouseId,
                        WarehouseCapacity = warehouse.VolumeCapacity,
                        DivisionId = warehouse.DivisionId,
                        WarehouseType = warehouse.Type
                    };

                    var products = await warehouseProductsHandler.GetByWarehouseAsync(warehouse.WarehouseId);
                    if (products.Any())
                    {
                        foreach (var p in products)
                        {
                            grpcWarehouse.Products.Add(new DivisionWarehouseProductsGrpc
                            {
                                WarehouseProductId = p.WarehouseProductId,
                                ProductDefinitionId = p.ProductDefinitionId,
                                Quantity = p.Quantity,
                                Quality = p.Quality,
                                CostPrice = p.CostPrice,
                                SalesPrice = p.SalesPrice,
                                SalesLimit = p.SalesLimit,
                                AvailableForSale = p.AvailableForSale
                            });
                        }

                        var maxUpdatedAt = products.Max(p => p.UpdatedAt);
                        grpcWarehouse.UpdatedAt = Timestamp.FromDateTime(maxUpdatedAt);
                    }

                    result.DivisionWarehouses.Add(grpcWarehouse);
                }

                result.UpdatedAt = Timestamp.FromDateTime(warehouses.Max(dw=>dw.UpdatedAt));
            }

            return result;
        }

        public override async Task<DivisionWarehouseUpdateResponse> Update(DivisionWarehouseUpdateRequest request, ServerCallContext context)
        {
            var response = new DivisionWarehouseUpdateResponse();

            // Validate request
            if (request.DivisionWarehouseId <= 0 || request.Products.Count == 0)
            {
                response.Success = false;
                response.Message = "Invalid request.";
                return response;
            }

            // Update warehouse products
            foreach (var product in request.Products)
            {
                var updateResult = await warehouseProductsHandler.UpdateProductAsync(
                    product.WarehouseProductId, product.SalesLimit, product.SalesPrice, product.AvailableForSale);
                if (!updateResult)
                {
                    response.Success = false;
                    response.Message = $"Failed to update product {product.WarehouseProductId}.";
                    return response;
                }
            }

            response.Success = true;
            response.Message = "Warehouse updated successfully.";
            return response;
        }
    }
}
