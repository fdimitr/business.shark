using System.Windows.Input;
using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync;
using BusinessSharkClient.Logic;
using BusinessSharkClient.Logic.ViewModels;
using BusinessSharkClient.Pages.Finance;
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
    private readonly int _divisionId;

    public SawmillDetailPage(GlobalDataProvider globalDataProvider, 
        DivisionSyncHandler divisionSyncHandler,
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
            DivisionPopup.SawmillName = SawmillDetail.Name!;
            DivisionPopup.Sizes = adjustedSizes;
            DivisionPopup.SelectedSizeItem = adjustedSizes.First(s=>s.Id == currentSizeId);

            DivisionPopup.Refresh();

            // Show Popup
            if (await DivisionPopup.ShowAsync(App.Summary.Balance))
            {
                var isChanged = SawmillDetail.Name != DivisionPopup.SawmillName 
                                || SawmillDetail.DivisionSizeId != DivisionPopup.SelectedSizeItem.Id;

                if (isChanged)
                {
                    App.Summary.Balance -= DivisionPopup.SelectedSizeItem.ConstructionCost;
                    SawmillDetail.Name = DivisionPopup.SawmillName;
                    SawmillDetail.DivisionSizeId = DivisionPopup.SelectedSizeItem.Id;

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
        try
        {
            EmployeesPopup.EmployeeQuantity = SawmillDetail.EmployeeCount;
            EmployeesPopup.MaxEmployeeQuantity = SawmillDetail.MaxEmployeeCount;
            EmployeesPopup.EmployeeQualification = SawmillDetail.Qualification;
            EmployeesPopup.CityEmployeeQualification = SawmillDetail.CityEmployeeQualification;
            EmployeesPopup.EmployeeSalary = SawmillDetail.Salary;
            EmployeesPopup.CityEmployeeSalary = SawmillDetail.CityEmployeeSalary;

            //Training
            EmployeesPopup.TrainingCostPerDay = SawmillDetail.TrainingCostPerDay;
            EmployeesPopup.Refresh();

            // Show Popup
            if (await EmployeesPopup.ShowAsync(SawmillDetail.TrainingDays))
            {

            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }
}
