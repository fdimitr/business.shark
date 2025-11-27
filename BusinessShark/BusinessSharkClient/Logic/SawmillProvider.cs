using System.Collections.ObjectModel;
using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Logic.Models;
using BusinessSharkShared;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkClient.Logic
{
    public class SawmillProvider(
        ILocalRepository<DivisionEntity> repo,
        ILocalRepository<DivisionSizeEntity> repoSize,
        GlobalDataProvider globalDataProvider)
    {
        public async Task<ObservableCollection<SawmillListGroup>> LoadList()
        {
            var sizes = await repoSize.GetAllAsync();
            var divisions = await repo.Query().Where(d=>d.DivisionType == DivisionType.Sawmill).ToListAsync();
            if (!divisions.Any())
                return new ObservableCollection<SawmillListGroup>();

            // Cache product definitions for fast lookup
            var productLookup = globalDataProvider.ProductDefinitions
                .ToDictionary(p => p.Id);

            var grouped = divisions
                .GroupBy(sw => new { sw.City, sw.CountryCode })
                .Select(group =>
                {
                    var sawmills = group.Select(de =>
                    {
                        productLookup.TryGetValue(de.ProductDefinitionId, out var productDef);

                        return new SawmillListModel
                        {
                            Id = de.Id,
                            Name = de.Name,
                            ProductName = productDef?.Name ?? "Unknown",
                            ProductIcon = productDef?.Icon,
                            DivisionSize = $"{sizes.First(sz => sz.Id == de.DivisionSizeId).Size} hectares"
                        };
                    });

                    return new SawmillListGroup(
                        group.Key.City,
                        $"{group.Key.CountryCode.ToLowerInvariant()}.png",
                        sawmills
                    );
                });

            return new ObservableCollection<SawmillListGroup>(grouped);

        }

        public async Task<DivisionEntity> LoadDetail(int divisionId)
        {
            var response = await repo.GetByIdAsync(divisionId);
            if (response == null) throw new Exception($"Sawmill wasn't found by id = {divisionId}");
            return response;
        }

        public async Task<bool> UpdateDivisionAsync(int divisionId, string name, int divisionSizeId)
        {
            var division = await repo.GetByIdAsync(divisionId);
            if (division == null) return false;

            division.Name = name;
            division.DivisionSizeId = divisionSizeId;
            division.IsDirty = true;
            await repo.UpsertAsync(division, CancellationToken.None);
            return true;
        }
    }
}
