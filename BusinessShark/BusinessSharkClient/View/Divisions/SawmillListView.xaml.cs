using BusinessSharkClient.Logic;
using BusinessSharkClient.Logic.Models;
using BusinessSharkClient.Pages;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync;

namespace BusinessSharkClient.View.Divisions;

public partial class SawmillListView : ContentView, INotifyPropertyChanged
{
    public ICommand OpenDetailsCommand { get; }

    private ObservableCollection<SawmillListGroup> _groupedSawmills =
    [
        new SawmillListGroup("Loading...", "loading.png", new List<SawmillListModel>
        {
            new SawmillListModel { Name = "Please wait", ProductName = "Loading data...", DivisionSize = string.Empty}
        })
    ];

    public ObservableCollection<SawmillListGroup> GroupedSawmills
    {
        get => _groupedSawmills;
        set
        {
            if (_groupedSawmills != value)
            {
                _groupedSawmills = value;
                OnPropertyChanged();
            }
        }
    }

    private readonly SawmillProvider _sawmillProvider;
    private readonly GlobalDataProvider _globalDataProvider;
    private readonly DivisionTransactionProvider _transactionProvider;
    private readonly DivisionWarehouseProvider _warehouseProvider;
    private readonly ILocalRepository<DivisionSizeEntity> _repoDivisionSize;
    private readonly ToolsProvider _toolsProvider;
    private readonly EmployeesProvider _employeesProvider;
    private readonly DivisionSyncHandler _divisionSyncHandler;
    private readonly EmployeesSyncHandler _employeesSyncHandler;

    public SawmillListView(GlobalDataProvider globalDataProvider, SawmillProvider sawmillProvider,
        DivisionTransactionProvider transactionProvider, DivisionWarehouseProvider warehouseProvider,
        ILocalRepository<DivisionSizeEntity> repoDivisionSize, ToolsProvider toolsProvider,
        EmployeesProvider employeesProvider, DivisionSyncHandler divisionSyncHandler,
        EmployeesSyncHandler employeesSyncHandler)
    {
        _sawmillProvider = sawmillProvider;
        _globalDataProvider = globalDataProvider;
        _transactionProvider = transactionProvider;
        _warehouseProvider = warehouseProvider;
        _repoDivisionSize = repoDivisionSize;
        _toolsProvider = toolsProvider;
        _employeesProvider = employeesProvider;
        _divisionSyncHandler = divisionSyncHandler;
        _employeesSyncHandler = employeesSyncHandler;
        InitializeComponent();

        OpenDetailsCommand = new Command<SawmillListModel>(OnOpenDetails);
        Loaded += OnLoadingView;

        BindingContext = this;
        _transactionProvider = transactionProvider;
    }

    public async void OnLoadingView(object? sender, EventArgs e)
    {
        try
        {
            GroupedSawmills = await _sawmillProvider.LoadList();
        }
        catch (Exception ex)
        {
            if (this.Parent is ContentPage page)
                await page.DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }

    public new event PropertyChangedEventHandler? PropertyChanged;
    protected new void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private async void OnOpenDetails(SawmillListModel sawmill)
    {
        try
        {
            var sawmillDetailPage = new SawmillDetailPage(_globalDataProvider, _divisionSyncHandler, _employeesSyncHandler, _sawmillProvider, _transactionProvider,
                _warehouseProvider, _repoDivisionSize, _toolsProvider, _employeesProvider, _transactionProvider, sawmill.Id);
            await Navigation.PushAsync(sawmillDetailPage);
        }
        catch (Exception ex)
        {
            if (this.Parent is ContentPage page)
                await page.DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }
}