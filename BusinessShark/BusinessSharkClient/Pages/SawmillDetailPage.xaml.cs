using System.Windows.Input;
using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync;
using BusinessSharkClient.Logic;
using BusinessSharkClient.Logic.ViewModels;
using BusinessSharkClient.Pages.Finance;
using BusinessSharkClient.View.DivisionDetail;
using BusinessSharkShared;

namespace BusinessSharkClient.Pages;

public partial class SawmillDetailPage : ContentPage
{
    public ICommand OpenDivisionAnalyticsCommand { get; }
    public ICommand OpenFinancialStatisticsCommand { get; }
    public ICommand OpenDivisionWarehouseCommand { get; }

    public SawmillDetailViewModel SawmillDetail { get; set; }

    private readonly DivisionTransactionProvider _transactionProvider;
    private readonly DivisionWarehouseProvider _warehouseProvider;
    private readonly GlobalDataProvider _globalDataProvider;
    private readonly DivisionSyncHandler _divisionSyncHandler;
    private readonly EmployeesSyncHandler _employeesSyncHandler;
    private readonly int _divisionId;
    private DivisionDetailEditPopupView? _divisionPopup;
    private EmployeeEditPopupView? _employeesPopup;

    public SawmillDetailPage(GlobalDataProvider globalDataProvider, 
        DivisionSyncHandler divisionSyncHandler,
        EmployeesSyncHandler employeesSyncHandler,
        SawmillProvider sawmillProvider, 
        DivisionTransactionProvider transactionProvider,
        DivisionWarehouseProvider warehouseProvider,
        ILocalRepository<DivisionSizeEntity> repoDivisionSize,
        ToolsProvider toolsProvider,
        EmployeesProvider employeesProvider,
        DivisionTransactionProvider divisionTransactionProvider,
        int divisionId)
    {
        _transactionProvider = transactionProvider;
        _warehouseProvider = warehouseProvider;
        _globalDataProvider = globalDataProvider;
        _divisionSyncHandler = divisionSyncHandler;
        _employeesSyncHandler = employeesSyncHandler;
        _divisionId = divisionId;
        SawmillDetail = new SawmillDetailViewModel(globalDataProvider, sawmillProvider, repoDivisionSize, toolsProvider,
            employeesProvider, divisionTransactionProvider, _warehouseProvider)
        {
            Name = "Loading ..."
        };

        OpenDivisionAnalyticsCommand = new Command(OnOpenDivisionAnalytics);
        OpenFinancialStatisticsCommand = new Command(OnOpenFinancialStatistics);
        OpenDivisionWarehouseCommand = new Command(OnOpenDivisionWarehouse);

        InitializeComponent();
        Loaded += OnLoadingView;

        BindingContext = this;
        DataStackLayout.BindingContext = SawmillDetail;
    }

    private void OnOpenDivisionWarehouse(object obj)
    {
        Navigation.PushAsync(new DivisionWarehousePage(_warehouseProvider, _globalDataProvider, _divisionId, WarehouseType.Output));
    }

    private void OnOpenFinancialStatistics(object obj)
    {
        Navigation.PushAsync(new FinancialStatisticsPage(_transactionProvider, _divisionId));
    }

    private void OnOpenDivisionAnalytics(object obj)
    {
        Navigation.PushAsync(new DivisionAnalyticsPage(_transactionProvider, _divisionId));
    }

    private async void OnLoadingView(object? sender, EventArgs e)
    {
        try
        {
            await SawmillDetail.LoadAsync(_divisionId);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }

    // REVIEWED / IMPROVED
    private async void SawmillEdit_OnClicked(object? sender, EventArgs e)
    {
        try
        {
            if (_divisionPopup == null)
            {
                _divisionPopup = new DivisionDetailEditPopupView
                {
                    Header = "Edit Sawmill"
                };
                (this.Content as Layout)?.Children.Add(_divisionPopup);
            }
            

            var sizes = SawmillDetail.SizeViewModel.Sizes;
            var currentSizeId = SawmillDetail.DivisionSizeId;

            if (sizes.Count == 0)
            {
                // Nothing loaded yet
                await DisplayAlert("Warning", "Sizes are not loaded.", "OK");
                return;
            }

            var currentSize = sizes.FirstOrDefault(s => s.Id == currentSizeId);
            if (currentSize == null)
            {
                await DisplayAlert("Warning", "Current size not found.", "OK");
                return;
            }

            // Prepare upgrade options (only larger sizes)
            var adjustedSizes = sizes.Where(s => s.Id >= currentSizeId).ToList();

            // Calculate cumulative construction costs
            double totalCost = 0;
            foreach (var size in adjustedSizes)
            {
                if (size.Id == currentSizeId)
                {
                    size.ConstructionCost = 0;
                }
                else
                {
                    totalCost = size.ConstructionCost + totalCost;
                    size.ConstructionCost = totalCost;
                }
            }

            // Populate popup
            _divisionPopup.SawmillName = SawmillDetail.Name!;
            _divisionPopup.Sizes = adjustedSizes;
            _divisionPopup.SelectedSizeItem = adjustedSizes.First(s=>s.Id == currentSizeId);

            // Show Popup
            if (await _divisionPopup.ShowAsync(App.Summary.Balance))
            {
                var isChanged = SawmillDetail.Name != _divisionPopup.SawmillName 
                                || SawmillDetail.DivisionSizeId != _divisionPopup.SelectedSizeItem.Id;

                if (isChanged)
                {
                    App.Summary.Balance -= _divisionPopup.SelectedSizeItem.ConstructionCost;

                    SawmillDetail.Name = _divisionPopup.SawmillName;
                    SawmillDetail.DivisionSizeId = _divisionPopup.SelectedSizeItem.Id;

                    SawmillDetail.EmployeesQuantityView =  $"{SawmillDetail.EmployeesQuantity}  max({_divisionPopup.SelectedSizeItem.MaxEmployeesQuantity})";
                    SawmillDetail.ToolsQuantityView =  $"{SawmillDetail.ToolsQuantity}  max({_divisionPopup.SelectedSizeItem.MaxToolsQuantity})";

                    // Update division details locally
                    await SawmillDetail.UpdateDivisionAsync();

                    // Sync the changes with the server
                    await Task.Run(async () => await _divisionSyncHandler.PushAsync(CancellationToken.None));

                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }

    private async void EmployeesEdit_OnClicked(object? sender, EventArgs e)
    {
        const double tolerance = 0.01f;
        try
        {
            if (_employeesPopup == null)
            {
                _employeesPopup = new EmployeeEditPopupView
                {
                    Header = "Edit Employee"
                };
                (this.Content as Layout)?.Children.Add(_employeesPopup);
            }

            // Quantity
            _employeesPopup.MaxEmployeeQuantity = SawmillDetail.MaxEmployeeCount;
            _employeesPopup.EmployeesQuantity = SawmillDetail.EmployeesQuantity;
            _employeesPopup.CurrentEmployeeQuantity = SawmillDetail.EmployeesQuantity;

            // Qualification and Skill Level
            _employeesPopup.EmployeeQualification = SawmillDetail.Qualification;
            _employeesPopup.CityEmployeeQualification = SawmillDetail.CityEmployeeQualification;
            _employeesPopup.EmployeeSkillLevel = SawmillDetail.EmployeeSkillLevel;

            // Salary
            _employeesPopup.EmployeeSalary = SawmillDetail.Salary;
            _employeesPopup.CityEmployeeSalary = SawmillDetail.CityEmployeeSalary;

            // Training
            _employeesPopup.TrainingCostPerDay = SawmillDetail.TrainingCostPerDay;

            // Show Popup
            if (await _employeesPopup.ShowAsync(SawmillDetail.TrainingDays))
            {
                if (_employeesPopup.EmployeesQuantity != SawmillDetail.EmployeesQuantity
                    || Math.Abs(_employeesPopup.EmployeeSalary - SawmillDetail.Salary) > tolerance
                    || _employeesPopup.GetTrainingDays() != SawmillDetail.TrainingDays)
                {
                    SawmillDetail.EmployeesQuantity = _employeesPopup.EmployeesQuantity;
                    SawmillDetail.Salary = _employeesPopup.EmployeeSalary;
                    SawmillDetail.TrainingDays = _employeesPopup.GetTrainingDays();
                    SawmillDetail.TrainingCostPerDay = _employeesPopup.TrainingCostPerDay;
                    SawmillDetail.Qualification = _employeesPopup.EmployeeQualification;
                    SawmillDetail.EmployeeSkillLevel = _employeesPopup.EmployeeSkillLevel;

                    // Update employees details locally
                    await SawmillDetail.UpdateEmployeesAsync();

                    // Sync the changes with the server
                    await Task.Run(async () => await _employeesSyncHandler.PushAsync(CancellationToken.None));
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }
}
