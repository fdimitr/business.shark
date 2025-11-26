using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessSharkClient.Data.Entities.Interfaces;

namespace BusinessSharkClient.Data.Entities
{
    public class DivisionSizeEntity : IEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsDirty { get; set; }
        public bool IsDeleted { get; set; }
        public int DivisionTypeId { get; set; }
        public int Size { get; set; }
        public double ConstructionCost { get; set; }
        public int MaxEmployeesQuantity { get; set; }
        public int MaxToolsQuantity { get; set; }

        public int WarehouseVolume { get; set; }

        [NotMapped]
        public string SelectedValue => $"{Size} hectares";
        public object[] GetKeyValues() => [Id];

    }
}
