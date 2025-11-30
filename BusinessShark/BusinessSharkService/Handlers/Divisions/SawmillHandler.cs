using System.Diagnostics;
using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Divisions.RawMaterialProducers;
using BusinessSharkService.DataAccess.Models.Finance;
using BusinessSharkService.DataAccess.Models.Items;
using BusinessSharkService.Extensions;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkShared;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers.Divisions
{
    public class SawmillHandler(IWorldContext worldContext, DataContext dbContext) : DivisionHandler<Sawmill>(worldContext, dbContext)
    {
        public async Task<List<Sawmill>> LoadListAsync(int companyId, DateTime timeStamp)
        {
            return await DbContext.Sawmills
                .AsNoTracking()
                .Include(s=>s.DivisionSize)
                .Include(s => s.City)
                    .ThenInclude(c => c!.Country)
                .Where(s => s.CompanyId == companyId && s.UpdatedAt > timeStamp)
                .ToListAsync();
        }

        public async Task<Sawmill?> LoadAsync(int divisionId)
        {
            return await DbContext.Sawmills
                .AsNoTracking()
                .Include(s => s.DivisionSize)
                .Include(s => s.ProductDefinition)
                .Include(s => s.Tools)
                .Include(s => s.Employees)
                .Include(s => s.Warehouses!.Where(w=>w.Type == (int)WarehouseType.Output))
                    .ThenInclude(w => w.Products)
                .Include(s => s.DivisionTransactions)
                .Include(s => s.DeliveryRoutes)
                .Include(s => s.City)
                    .ThenInclude(c => c!.Country)
                .FirstOrDefaultAsync(s => s.DivisionId == divisionId);
        }

        public override void CalculateCosts(Sawmill sawmill, int quantityProduced, double qualityProduced)
        {
            if (sawmill is null) throw new ArgumentNullException(nameof(sawmill));

            double maintenanceCostsAmount = 0;
            if (sawmill.Tools != null)
            {
                maintenanceCostsAmount = sawmill.Tools.MaintenanceCostsAmount;
                sawmill.Tools.MaintenanceCostsAmount = 0; // Reset after accounting for costs
            }

            sawmill.DivisionTransactions ??= new List<DivisionTransaction>();
            var currentTransaction = sawmill.DivisionTransactions.FirstOrDefault(dt=>dt.TransactionDate.Date == WorldContext.CurrentDate.Date);
            if (currentTransaction == null)
            {
                sawmill.CurrentTransactions = new DivisionTransaction();
                sawmill.DivisionTransactions.Add(sawmill.CurrentTransactions);
            }
            else
            {
                sawmill.CurrentTransactions = currentTransaction;
            }

            var tran = sawmill.CurrentTransactions;
            tran.DivisionId = sawmill.DivisionId;
            tran.TransactionDate = WorldContext.CurrentDate;
            tran.ReplenishmentOfStocksAmount = sawmill.PlantingCosts;
            tran.EmployeeSalariesAmount = sawmill.Employees != null
                ? sawmill.Employees.SalaryPerEmployee * sawmill.Employees.TotalQuantity
                : 0;
            tran.MaintenanceCostsAmount = maintenanceCostsAmount;
            tran.RentalCostsAmount = sawmill.RentalCost;
            tran.QuantityProduced = quantityProduced;
            tran.QualityProduced = qualityProduced;
            
            sawmill.PlantingCosts = 0.0; // Reset planting costs after accounting for them
        }

        /// <summary>
        /// Initiates the calculation process for a given sawmill, determining the production quality and quantity.
        /// </summary>
        /// <remarks>This method calculates the production quality and quantity based on the provided
        /// sawmill's current state. If the sawmill's product definition is <see langword="null"/>, the method returns
        /// without performing any calculations. The method adjusts the calculated quantity based on the sawmill's raw
        /// material reserves, ensuring the quantity is non-negative. If the adjusted quantity is greater than zero, it
        /// adds a new product to the sawmill's warehouse input.</remarks>
        /// <param name="sawmill">The sawmill for which the calculation is to be performed. Cannot be <see langword="null"/>.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="sawmill"/> is <see langword="null"/>.</exception>
        public override void StartCalculation(Sawmill sawmill)
        {
            if (sawmill is null) throw new ArgumentNullException(nameof(sawmill));
            if (sawmill.ProductDefinitionId <= 0 || sawmill.WarehouseProductInput is null) return;

            sawmill.ProductDefinition = WorldContext.ProductDefinitions[sawmill.ProductDefinitionId];

            // Calculate production quality and quantity
            var quality = CalculateProductionQuality(sawmill);
            var quantity = CalculateProductionQuantity(sawmill);

            // Adjust quantity based on raw material reserves, ensure non-negative
            var adjustedQuantity = quantity > sawmill.RawMaterialReserves ? Math.Max(0.0, quantity - sawmill.RawMaterialReserves) : quantity;
            if (adjustedQuantity <= 0.0) return;

            var addedQuantity = (int)Math.Round(adjustedQuantity);

            // Add to temporary warehouse to the end of calculation process
            sawmill.WarehouseProductInput.Add(new WarehouseProduct
            {
                WarehouseId = sawmill.InputWarehouse!.WarehouseId,
                ProductDefinitionId = sawmill.ProductDefinitionId,
                ProductDefinition = sawmill.ProductDefinition,
                Quality = quality,
                Quantity = addedQuantity
            });
        }

        /// <summary>
        /// Finalizes the calculation for the sawmill division by transferring produced items
        /// from the input warehouse to the output warehouse, updating quantities and qualities.
        /// </summary>
        /// <param name="sawmill">The sawmill division to complete calculation for.</param>
        public override void CompleteCalculation(Sawmill sawmill)
        {
            if (sawmill is null) throw new ArgumentNullException(nameof(sawmill));
            if (sawmill.ProductDefinitionId <= 0
                || sawmill.WarehouseProductInput is null
                || sawmill.WarehouseProductOutput is null)  return;

            // Try to get the product just produced in the input warehouse
            if (sawmill.WarehouseProductInput.TryGetItem(sawmill.ProductDefinitionId, out var addedItem))
            {
                // Adjusting the quantity based on available warehouse space
                AdjustingQuantityByWarehouseCapacity(addedItem, sawmill);
                if (addedItem.Quantity > 0)
                {
                    // If the output warehouse already contains this product, update its quantity and quality
                    if (sawmill.WarehouseProductOutput.TryGetItem(sawmill.ProductDefinitionId, out var item))
                    {
                        // Calculate new average quality based on existing and added quantities/qualities
                        var newQuality = CalculateWarehouseQuality(item.Quantity, item.Quality, addedItem.Quantity,
                            addedItem.Quality);
                        item.Quality = newQuality;
                        // Add all produced quantities from input warehouse to output warehouse
                        item.Quantity += sawmill.WarehouseProductInput.Sum(i => i.Quantity);
                        item.UpdatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        // If product does not exist in output warehouse, add it as a new entry
                        var totalQuantity = addedItem.Quantity;
                        var averageQuality = addedItem.Quality;
                        sawmill.WarehouseProductOutput.Add(new WarehouseProduct
                        {
                            WarehouseId = sawmill.OutputWarehouse!.WarehouseId,
                            ProductDefinitionId = sawmill.ProductDefinitionId,
                            Quality = averageQuality,
                            Quantity = totalQuantity,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }
                }

                // Deduct used raw materials from reserves
                sawmill.RawMaterialReserves -= addedItem.Quantity;
                // Clear the input warehouse after transferring items
                sawmill.WarehouseProductInput.Clear();
            }

            // Recalculate costs after completing production
            CalculateCosts(sawmill, addedItem?.Quantity ?? 0, addedItem?.Quality ?? 0);

        }

        private void AdjustingQuantityByWarehouseCapacity(WarehouseProduct addedItem, Sawmill sawmill)
        {
            if (sawmill.WarehouseProductOutput is null || sawmill.ProductDefinition is null)
            {
                Debug.Fail("sawmill.WarehouseProductOutput is null OR sawmill.ProductDefinition is null");
            }

            var freeSpace = sawmill.OutputWarehouse.VolumeCapacity - sawmill.WarehouseProductOutput.Sum(i => i.Quantity * sawmill.ProductDefinition.Volume);
            addedItem.Quantity = freeSpace <= 0
                ? 0
                : (int)Math.Truncate(Math.Min(addedItem.Quantity, freeSpace / sawmill.ProductDefinition.Volume));
        }


        internal static double CalculateProductionQuality(Sawmill sawmill)
        {
            var itemDef = sawmill.ProductDefinition;
            if (itemDef is null || sawmill.Tools is null || sawmill.Employees is null)
            {
                return 0;
            }

            // Calculate quality based on resource deposit quality, tech level, tools, and employee skill
            var quality = sawmill.ResourceDepositQuality *
                (sawmill.TechLevel * itemDef.TechImpactQuality +
                sawmill.Tools!.TechLevel * itemDef.ToolImpactQuality +
                sawmill.Employees!.Qualification * itemDef.WorkerImpactQuality);

            // Adjust quality by tools efficiency
            // the impact is reduced by half compared to the quantity calculation
            return quality * ((1 - sawmill.Tools.Efficiency) / 2 + sawmill.Tools.Efficiency);
        }

        internal static double CalculateProductionQuantity(Sawmill sawmill)
        {
            var itemDef = sawmill.ProductDefinition;
            if (itemDef is null || sawmill.Tools is null || sawmill.Employees is null)
            {
                return 0;
            }
            if (sawmill.DivisionSize is null) return 0;

            // Calculate base quantity based on the accessible tools and employees
            var employeePerTool = sawmill.DivisionSize.MaxEmployeesQuantity / sawmill.DivisionSize.MaxToolsQuantity;
            // Determine how many tools can be effectively used given the number of employees
            var accessibleTools = (double)Math.Min(sawmill.DivisionSize.MaxToolsQuantity, Math.Truncate((decimal)sawmill.Employees.TotalQuantity / employeePerTool));

            // Calculate quantity coefficient based on tech level, tools, and employee skill
            var quantityCoefficient = sawmill.TechLevel * itemDef.TechImpactQuantity +
                sawmill.Tools.TechLevel * itemDef.ToolImpactQuantity +
                sawmill.Employees.Qualification * itemDef.WorkerImpactQuantity;

            // Adjust quantity by tools efficiency
            quantityCoefficient = quantityCoefficient / 2 * sawmill.Tools.Efficiency;

            return itemDef.BaseProductionCount * quantityCoefficient * accessibleTools;
        }
    }
}
