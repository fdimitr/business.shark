using BusinessSharkService.DataAccess.Models.Player;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.DataAccess.Models.Finance
{
    public class FinancialTransaction
    {
        [Key]
        public int FinancialTransactionId { get; set; }
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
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

        public long CalculationMilliseconds { get; set; }
    }
}
