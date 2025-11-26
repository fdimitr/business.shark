using BusinessSharkService.DataAccess.Models.Items;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.DataAccess.Models.Divisions
{
    [Comment("Standard Warehouse. Part of Division")]
    public class Warehouse
    {
        public int WarehouseId { get; set; }
        public int VolumeCapacity { get; set; }
        public int DivisionId { get; set; }
        public Division? Division { get; set; }
        public int Type { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public List<WarehouseProduct>? Products { get; set; } = new();
    }
}
