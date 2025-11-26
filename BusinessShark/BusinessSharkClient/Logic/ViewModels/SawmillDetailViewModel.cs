using System.Collections.ObjectModel;
using System.Windows.Input;
using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Logic.Models;
using BusinessSharkShared;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BusinessSharkClient.Logic.ViewModels
{
    public partial class SawmillDetailViewModel : ObservableObject
    {
        public ICommand SaveDivisionDetailCommand { get; }
        private readonly SawmillProvider _sawmillProvider;
        private readonly GlobalDataProvider _globalDataProvider;
        private readonly ToolsProvider _toolsProvider;
        private readonly EmployeesProvider _employeesProvider;
        private readonly DivisionTransactionProvider _divisionTransactionProvider;
        private readonly DivisionWarehouseProvider _warehouseProvider;

        public SawmillDetailViewModel(GlobalDataProvider globalDataProvider, 
            SawmillProvider sawmillProvider,
            ILocalRepository<DivisionSizeEntity> repoDivisionSize,
            ToolsProvider toolsProvider,
            EmployeesProvider employeesProvider,
            DivisionTransactionProvider divisionTransactionProvider,
            DivisionWarehouseProvider warehouseProvider)
        {
            _sawmillProvider = sawmillProvider;
            _toolsProvider = toolsProvider;
            _globalDataProvider = globalDataProvider;
            _employeesProvider = employeesProvider;
            _divisionTransactionProvider = divisionTransactionProvider; 
            _warehouseProvider = warehouseProvider;
            SaveDivisionDetailCommand = new Command(OnSaveDivisionDetail);
            SizeViewModel = new(repoDivisionSize);

        }

        private void OnSaveDivisionDetail(object obj)
        {
        }

        public int DivisionId { get; set; }

        [ObservableProperty]
        private ImageSource? productIcon;

        [ObservableProperty]
        private string? name;

        [ObservableProperty]
        private string? description;

        [ObservableProperty]
        private string? city;

        [ObservableProperty]
        private string? countryFlag;

        [ObservableProperty]
        private int volumeCapacity;

        [ObservableProperty]
        private double techLevel;

        [ObservableProperty]
        private double resourceDepositQuality;


        [ObservableProperty]
        private int lastProductionQuantity;

        [ObservableProperty]
        private double lastProductionQuality;

        [ObservableProperty]
        private double balance;

        [ObservableProperty]
        private double quantityBonus;

        [ObservableProperty]
        private double qualityBonus;

        [ObservableProperty]
        private int workerCount;

        [ObservableProperty]
        private double qualification;

        [ObservableProperty]
        private double salary;

        [ObservableProperty]
        private double trainingProgress;

        [ObservableProperty]
        private int equipmentCount;

        [ObservableProperty]
        private double equipmentTechLevel;

        [ObservableProperty]
        private double wear;

        [ObservableProperty]
        private double efficiency;

        public DivisionSizeViewModel SizeViewModel { get; }

        public int DivisionSizeId { get; set; }


        internal async Task LoadAsync(int divisionId)
        {
            var response = await _sawmillProvider.LoadDetail(divisionId);

            await SizeViewModel.LoadAsync(DivisionType.Sawmill);

            // Cache product definitions for fast lookup
            var productDefinition = _globalDataProvider.ProductDefinitions.FirstOrDefault(p => p.ProductDefinitionId == response.ProductDefinitionId);

            // SAWMILL
            DivisionId = divisionId;
            DivisionSizeId = response.DivisionSizeId;
            Name = response.Name;
            Description = response.Description;
            City = response.City;
            CountryFlag = $"{response.CountryCode.ToLowerInvariant()}.png";
            VolumeCapacity = response.VolumeCapacity;
            TechLevel = response.TechLevel;
            ResourceDepositQuality = response.ResourceDepositQuality;

            if (productDefinition != null)
            {
                ProductIcon = productDefinition.Image;
            }

            // PRODUCTION
            QualityBonus = response.QualityBonus;
            QuantityBonus = response.QuantityBonus;

            // Transactions
            var transactions = await _divisionTransactionProvider.LoadAsync(divisionId);
            var divisionStatistics = DivisionTransactionViewModel.GetLastTransaction(transactions);
            Balance = divisionStatistics.Balance;
            LastProductionQuantity = divisionStatistics.QuantityProduced;
            LastProductionQuality = divisionStatistics.QualityProduced;

            // Employee
            var employees = await _employeesProvider.LoadAsync(divisionId);
            WorkerCount = employees.TotalQuantity;
            Qualification = employees.SkillLevel;
            Salary = employees.Salary;
            TrainingProgress = 0;

            // Equipment
            var tools = await _toolsProvider.LoadAsync(divisionId);
            EquipmentCount = tools.Quantity;
            EquipmentTechLevel = tools.TechLevel;
            Wear = tools.Wear;
            Efficiency = tools.Efficiency;
        }

        internal async Task<bool> UpdateDivisionAsync()
        {
            var result = await _sawmillProvider.UpdateDivisionAsync(DivisionId, Name!, DivisionSizeId);

            var size = SizeViewModel.Sizes.FirstOrDefault(s => s.Id == DivisionSizeId);
            if (size != null)
            {
                result &= await _warehouseProvider.UpdatedCapacityAsync(DivisionId, size.WarehouseVolume);
            }

            return result;
        }

    }
}
