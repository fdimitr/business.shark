using BusinessSharkClient.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkClient.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<DivisionSizeEntity> DivisionSizes => Set<DivisionSizeEntity>();
        public DbSet<ProductWarehouseEntity> Products => Set<ProductWarehouseEntity>();
        public DbSet<WarehouseEntity> Warehouses => Set<WarehouseEntity>();
        public DbSet<DivisionTransactionEntity> DivisionTransactions => Set<DivisionTransactionEntity>();
        public DbSet<EmployeesEntity> Employees => Set<EmployeesEntity>();
        public DbSet<CityEntity> Cities => Set<CityEntity>();
        public DbSet<CountryEntity> Countries => Set<CountryEntity>();
        public DbSet<ToolsEntity> Tools => Set<ToolsEntity>();
        public DbSet<ProductCategoryEntity> Categories => Set<ProductCategoryEntity>();
        public DbSet<ComponentUnitEntity> ComponentUnits => Set<ComponentUnitEntity>();
        public DbSet<DivisionEntity> Divisions => Set<DivisionEntity>();
        public DbSet<ProductDefinitionEntity> ProductDefinitions => Set<ProductDefinitionEntity>();
        public DbSet<DataState> DataStates => Set<DataState>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductDefinitionEntity>()
                .HasMany(pd => pd.ComponentUnits)
                .WithOne(cu => cu.ProductDefinition)
                .HasForeignKey(cu => cu.ProductDefinitionId);

            modelBuilder.Entity<WarehouseEntity>()
                .HasMany(w => w.Products)
                .WithOne(p => p.Warehouse)
                .HasForeignKey(p => p.WarehouseId);
        }
    }
}
