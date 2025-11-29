using System.Windows.Input;
using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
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
        private string? cityName;

        [ObservableProperty]
        private string? countryFlag;

        [ObservableProperty]
        private int divisionSize;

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
        private int employeeCount;

        [ObservableProperty]
        private double qualification;

        [ObservableProperty]
        private double salary;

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

        internal int MaxEmployeeCount { get; set; }
        internal double CityEmployeeSalary { get; set; }
        internal double CityEmployeeQualification { get; set; }
        internal int TrainingDays { get; set; }
        internal double TrainingCostPerDay { get; set; }
        internal double TrainingQualificationPerDay { get; set; }


        internal async Task LoadAsync(int divisionId)
        {
            var response = await _sawmillProvider.LoadDetail(divisionId);

            await SizeViewModel.LoadAsync(DivisionType.Sawmill);

            // Cache product definitions for fast lookup
            var productDefinition = _globalDataProvider.ProductDefinitions.FirstOrDefault(p => p.Id == response.ProductDefinitionId);

            // SAWMILL
            DivisionId = divisionId;
            DivisionSizeId = response.DivisionSizeId;
            Name = response.Name;
            Description = response.Description;
            CityName = response.City;
            CountryFlag = $"{response.CountryCode.ToLowerInvariant()}.png";
            TechLevel = response.TechLevel;
            ResourceDepositQuality = response.ResourceDepositQuality;

            // SIZE
            var sz = SizeViewModel.Sizes.FirstOrDefault(s => s.Id == DivisionSizeId);
            if (sz != null)
            {
                DivisionSize = sz.Size;

                MaxEmployeeCount = sz.MaxEmployeesQuantity;
            }

            if (productDefinition != null)
            {
                ProductIcon = productDefinition.Icon;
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
            EmployeeCount = employees.TotalQuantity;
            Qualification = employees.SkillLevel;
            Salary = employees.Salary;
            TrainingCostPerDay = employees.TrainingCostPerDay;
            TrainingQualificationPerDay = employees.TrainingQualificationPerDay;
            TrainingDays = employees.TrainingDays;

            // Equipment
            var tools = await _toolsProvider.LoadAsync(divisionId);
            EquipmentCount = tools.Quantity;
            EquipmentTechLevel = tools.TechLevel;
            Wear = tools.Wear;
            Efficiency = tools.Efficiency;

            // City Info
            var city = _globalDataProvider.Cities.FirstOrDefault(c => c.Name == response.City);
            if (city != null)
            {
                CityEmployeeSalary = city.AverageSalary;
                CityEmployeeQualification = city.AverageQualification;
            }
        }

        internal async Task<bool> UpdateDivisionAsync()
        {
            var result = await _sawmillProvider.UpdateDivisionAsync(DivisionId, Name!, DivisionSizeId);

            var sz = SizeViewModel.Sizes.FirstOrDefault(s => s.Id == DivisionSizeId);
            if (sz != null)
            {
                DivisionSize = sz.WarehouseVolume;
                result &= await _warehouseProvider.UpdatedCapacityAsync(DivisionId, sz.WarehouseVolume);
            }

            return result;
        }

    }
}
