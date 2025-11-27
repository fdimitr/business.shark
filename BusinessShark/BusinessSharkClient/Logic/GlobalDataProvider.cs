using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;

namespace BusinessSharkClient.Logic
{
    public class GlobalDataProvider(ILocalRepository<ProductDefinitionEntity> pDRepo, ILocalRepository<ComponentUnitEntity> cRepo, ILocalRepository<ProductCategoryEntity> pCRepo)
    {
        public List<ProductDefinitionEntity> ProductDefinitions { get; set; } = new();
        public List<ProductCategoryEntity> ProductCategories { get; set; } = new();

        public async Task LoadData()
        {
            // Product Category
            ProductCategories = await pCRepo.GetAllAsync();

            // Product Definition
            ProductDefinitions = await pDRepo.GetAllAsync();

            var components = await cRepo.GetAllAsync();

            foreach (var def in ProductDefinitions)
            {
                def.ComponentUnits = components.Where(c => c.ProductDefinitionId == def.Id).ToList();
            }
        }
    }
}
