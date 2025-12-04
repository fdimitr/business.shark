using System.ComponentModel;

namespace BusinessSharkShared
{
    public enum ProductType
    {
        Wood = 1,
        Leather = 2,
        Bed = 3,
        Chair = 4,
        Table = 5,
        Clay = 6,
        Sofa = 7,
        Coal = 8,
        IronOre = 9,
        CopperOre = 10,
        Clayware = 11,
        Quartz = 12,
    }

    public enum WarehouseType
    {
        Input = 0,
        Output = 1
    }

    public enum DivisionType
    {
        Sawmill = 0,
        Factory = 1,
        DistributionCenter = 2,
        Store = 3
    }

    public static class EntityNames
    {
        public const string City = "City";
        public const string Country = "Country";
        public const string DivisionSize = "DivisionSize";
        public const string Division = "Division";
        public const string DivisionTransaction = "DivisionTransaction";
        public const string Employee = "Employees";
        public const string ProductCategory = "ProductCategory";
        public const string ProductDefinition = "ProductDefinition";
        public const string Tools = "Tools";
        public const string Warehouse = "Warehouse";

    }
}