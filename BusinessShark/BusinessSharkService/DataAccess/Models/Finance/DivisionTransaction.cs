using System.ComponentModel.DataAnnotations;
using BusinessSharkService.DataAccess.Models.Divisions;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.DataAccess.Models.Finance
{
    public class DivisionTransaction
    {
        [Key]
        public int DivisionTransactionsId { get; set; }
        public int DivisionId { get; set; }
        public Division? Division { get; set; } = null!;
        public DateTime TransactionDate { get; set; }

        public double SalesProductsAmount { get; set; }

        public double PurchasedProductsAmount { get; set; }
        public double TransportCostsAmount { get; set; }
        public double EmployeeSalariesAmount { get; set; }
        public double MaintenanceCostsAmount { get; set; }
        public double IncomeTaxAmount { get; set; }
        public double RentalCostsAmount { get; set; }
        public double EmployeeTrainingAmount { get; set; }
        public double CustomAmount { get; set; }
        public double AdvertisingCostsAmount { get; set; }

        [Comment("Amount of BusinessFormation like division creation, resizing, deletion. Immediately affects balance")]
        public double BusinessFormationAmount { get; set; }

        [Comment("Cost of replenishing raw materials. Immediately affects balance")]
        public double ReplenishmentOfStocksAmount { get; set; }

        // Production statistics
        public int QuantityProduced { get; set; }
        public double QualityProduced { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
