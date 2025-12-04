using System.ComponentModel.DataAnnotations;
using BusinessSharkClient.Data.Entities.Interfaces;
using BusinessSharkShared;

namespace BusinessSharkClient.Data.Entities
{
    public class WarehouseEntity : IEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsDirty { get; set; }
        public bool IsDeleted { get; set; }
        public WarehouseType Type { get; set; }
        public int DivisionId { get; set; }
        public double WarehouseCapacity { get; set; }
        public List<ProductWarehouseEntity> Products { get; set; } = new();
        public object[] GetKeyValues() => [Id];

    }
}
