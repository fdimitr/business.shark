using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models;
using BusinessSharkService.DataAccess.Models.Divisions;
using BusinessSharkService.DataAccess.Models.Divisions.RawMaterialProducers;
using BusinessSharkService.DataAccess.Models.Finance;
using BusinessSharkService.DataAccess.Models.Items;
using BusinessSharkService.Extensions;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkShared.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers.Divisions
{
    public abstract class DivisionHandler<T>(IWorldContext worldContext, DataContext dbContext) where T: Division
    {
        protected readonly IWorldContext WorldContext = worldContext;
        protected readonly DataContext DbContext = dbContext;

        public abstract void StartCalculation(T division);
        public abstract void CompleteCalculation(T division);
        public abstract void CalculateCosts(T division, int quantityProduced, double qualityProduced);

        public async Task<bool> UpdateDivisionAsync(int divisionId, int divisionSizeId, string name, string description)
        {
            // Find the division by its ID
            var division = await DbContext.Divisions.FindAsync(divisionId);
            if (division == null) return false;

            division.Name = name;
            division.Description = description;

            // Update division size and adjust warehouse capacity if it has changed
            if (division.DivisionSizeId != divisionSizeId)
            {
                var divisionSize = await DbContext.DivisionSizes.FindAsync(divisionSizeId);
                if (divisionSize != null)
                {
                    // UPDATE Division Size
                    var prevDivisionId = division.DivisionSizeId;
                    division.DivisionSizeId = divisionSizeId;

                    // UPDATE warehouses capacity based on the new division size
                    var warehouse = await DbContext.Warehouses.Where(w =>
                        w.DivisionId == divisionId).ToListAsync();
                    foreach (var wh in warehouse)
                    {
                        wh.VolumeCapacity = divisionSize.WarehouseVolume;
                    }

                    // CALCULATE Company Balance
                    var amount = DbContext.DivisionSizes.Where(ds => ds.DivisionSizeId > prevDivisionId && ds.DivisionSizeId <= divisionSizeId)
                        .Sum(ds => ds.ConstructionCost);

                    var company = DbContext.Companies.First(c => c.CompanyId == division.CompanyId);
                    company.Balance -= amount;

                    // ADD TO Division Transactions
                    var nextCalculationDate = WorldContext.CurrentDate.AddDays(1);
                    var transaction =
                        DbContext.DivisionTransactions.FirstOrDefault(dt =>
                            dt.TransactionDate.Date == nextCalculationDate.Date);

                    if (transaction != null)
                    {
                        transaction.BusinessFormationAmount += amount;
                    }
                    else
                    {
                        transaction = new DivisionTransaction
                        {
                            DivisionId = divisionId,
                            TransactionDate = nextCalculationDate,
                            BusinessFormationAmount = amount
                        };
                        DbContext.DivisionTransactions.Add(transaction);
                    }
                }
            }

            return await DbContext.SaveChangesAsync() > 0;
        }

        public void CalculationOfToolWear(T division)
        {
            if (division.Tools != null)
            {
                if (division.Tools.TechLevel < 1) division.Tools.TechLevel = 1;

                // Until the warranty expires, wear is not calculated.
                if (division.Tools.WarrantyDays > 0)
                {
                    division.Tools.WarrantyDays--;
                    return;
                }

                double k = Math.Log(10) / 99.0; // коэффициент подгонки
                double wear = 0.05 * Math.Exp(-k * (division.Tools.TechLevel - 1));
                division.Tools.WearCoefficient += wear;
                if (division.Tools.WearCoefficient > 1) division.Tools.WearCoefficient = 1;
            }
        }

        public void StartTransferItems(T division)
        {
            foreach (var route in division.DeliveryRoutes)
            {
                var fromDivision = WorldContext.Divisions[route.DivisionId];
                if (fromDivision.WarehouseProductOutput.TryGetItem(route.ProductDefinitionId, out var item))
                {
                    if (item is { Quantity: > 0 })
                    {
                        if (!division.WarehouseProductInput.TryGetItem(route.ProductDefinitionId, out var targetItem))
                        {
                            targetItem = (WarehouseProduct)item.Clone();
                        }

                        fromDivision.WarehouseProductOutput.TryGetItem(route.ProductDefinitionId, out var sourceItem);

                        if (item.Quantity >= route.DeliveryCount)
                        {
                            targetItem.ProcessingQuality =
                                CalculateWarehouseQuality(targetItem.ProcessingQuantity, targetItem.ProcessingQuality, route.DeliveryCount, sourceItem.Quality);

                            targetItem.ProcessingQuantity += route.DeliveryCount;
                            sourceItem.Quantity -= route.DeliveryCount;
                        }
                        else
                        {
                            targetItem.ProcessingQuality =
                                CalculateWarehouseQuality(targetItem.ProcessingQuantity, targetItem.ProcessingQuality, sourceItem.Quantity, sourceItem.Quality);
                            targetItem.ProcessingQuantity += sourceItem.Quantity;

                            sourceItem.Quantity = 0;
                            sourceItem.Quality = 0;
                        }
                    }
                }

            }

        }

        public void CompleteTransferItems(T division)
        {
            foreach (var route in division.DeliveryRoutes)
            {
                if (division.WarehouseProductInput.TryGetItem(route.ProductDefinitionId, out var item))
                {
                    if (item.ProcessingQuantity > 0)
                    {
                        var newQuality = CalculateWarehouseQuality(item);

                        item.Quantity += item.ProcessingQuantity;
                        item.Quality = newQuality;
                        item.UpdatedAt = DateTime.UtcNow;

                        item.ResetProcessing();
                    }
                }
            }
        }

        public void TrainingEmployees(T division)
        {
            var emp = division.Employees;
            if (emp == null) return;

            if (emp.TrainingDays > 0)
            {
                var city = WorldContext.GetCityById(division.CityId);
                if (city == null) return;

                var percentSalary = QualificationHelper.CalculateSalaryEfficiency(emp.SalaryPerEmployee, city.AverageSalary);
                emp.SkillLevel = QualificationHelper.GrowQualificationIterative(emp.SkillLevel, 1);
                emp.Qualification = emp.SkillLevel * percentSalary;

                // ADD training costs to Division Transactions
                var transactions = GetCurrentTransactions(division);
                transactions.EmployeeTrainingAmount += emp.TrainingCostPerDay;

                emp.TrainingDays--;
            }
        }

        internal static double CalculateWarehouseQuality(double existingQuantity, double existingQuality, double addedQuantity, double addedQuality)
        {
            double totalWeight = existingQuantity + addedQuantity;
            if (totalWeight == 0)
                throw new InvalidOperationException("Суммарное количество не может быть нулевым.");

            double weightedSum = existingQuality * existingQuantity + addedQuality * addedQuantity;
            return weightedSum / totalWeight;
        }

        internal static double CalculateWarehouseQuality(WarehouseProduct item)
        {
            return CalculateWarehouseQuality(item.Quantity, item.Quality, item.ProcessingQuantity, item.ProcessingQuality);
        }

        protected DivisionTransaction GetCurrentTransactions(T division)
        {
            division.DivisionTransactions ??= new List<DivisionTransaction>();
            var currentTransaction = division.DivisionTransactions.FirstOrDefault(dt => dt.TransactionDate.Date == WorldContext.CurrentDate.Date);
            if (currentTransaction == null)
            {
                division.CurrentTransactions = new DivisionTransaction
                {
                    TransactionDate = WorldContext.CurrentDate
                };
                division.DivisionTransactions.Add(division.CurrentTransactions);
            }
            else
            {
                division.CurrentTransactions = currentTransaction;
            }

            return division.CurrentTransactions;
        }



    }
}
