using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkShared;

namespace BusinessSharkClient.Logic.ViewModels
{
    public class DivisionSizeViewModel(ILocalRepository<DivisionSizeEntity> repo)
    {
        public List<DivisionSizeEntity> Sizes { get; set; } = new();

        public async Task LoadAsync(DivisionType divisionTypeId)
        {
            var sizes = await repo.GetAllAsync();
            Sizes.AddRange(sizes.Where(size => size.DivisionTypeId == (int)divisionTypeId));
        }
    }
}
