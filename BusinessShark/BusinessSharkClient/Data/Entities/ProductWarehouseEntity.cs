using System.ComponentModel.DataAnnotations;
using BusinessSharkClient.Data.Entities.Interfaces;

namespace BusinessSharkClient.Data.Entities
{
    public class ProductWarehouseEntity : IEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsDirty { get; set; }
        public bool IsDeleted { get; set; }

        public int WarehouseId { get; set; }
        public int ProductDefinitionId { get; set; }
        public int Quantity { get; set; }
        public double Quality { get; set; }
        public double CostPrice { get; set; }
        public double SalesPrice { get; set; }
        public int SalesLimit { get; set; }
        public bool AvailableForSale { get; set; }
        public WarehouseEntity? Warehouse { get; set; }

        public object[] GetKeyValues() => [Id];
    }
}
