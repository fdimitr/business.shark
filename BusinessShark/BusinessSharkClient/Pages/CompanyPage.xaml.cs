using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Data.Repositories.Interfaces;
using BusinessSharkClient.Data.Sync;
using BusinessSharkClient.Logic;
using BusinessSharkClient.View.Divisions;

namespace BusinessSharkClient.Pages;

public partial class CompanyPage : ContentPage
{
    private readonly SawmillProvider _sawmillProvider;
    private readonly GlobalDataProvider _globalDataProvider; 
    private readonly DivisionTransactionProvider _transactionProvider;
    private readonly DivisionWarehouseProvider _warehouseProvider;
    private readonly ILocalRepository<DivisionSizeEntity> _repoDivisionSize;
    private readonly ToolsProvider _toolsProvider;
    private readonly EmployeesProvider _employeesProvider;
    private readonly DivisionSyncHandler _divisionSyncHandler;
    private readonly EmployeesSyncHandler _employeesSyncHandler;

    private string _selectedSection = "Stores";
    public string SelectedSection
    {
        get => _selectedSection;
        set
        {
            if (_selectedSection != value)
            {
                _selectedSection = value;
                OnPropertyChanged();
            }
        }
    }

    public CompanyPage(GlobalDataProvider globalDataProvider, SawmillProvider sawmillProvider, DivisionTransactionProvider divisionTransactionProvider, 
        DivisionWarehouseProvider warehouseProvider, ILocalRepository<DivisionSizeEntity> repoDivisionSize, ToolsProvider toolsProvider, EmployeesProvider employeesProvider, DivisionSyncHandler divisionSyncHandler, EmployeesSyncHandler employeesSyncHandler)
    {
		InitializeComponent();
        _sawmillProvider = sawmillProvider;
        _globalDataProvider = globalDataProvider;
        _transactionProvider = divisionTransactionProvider;
        _warehouseProvider = warehouseProvider;
        _repoDivisionSize = repoDivisionSize;
        _toolsProvider = toolsProvider;
        _employeesProvider = employeesProvider;
        _divisionSyncHandler = divisionSyncHandler;
        _employeesSyncHandler = employeesSyncHandler;
        SelectedSection = "Stores";

        DynamicContentArea.Content = new StoresListView();
        BindingContext = this;
    }

    public Command<string> SelectSectionCommand => new(OnSectionSelected);

    private void OnSectionSelected(string section)
    {
        SelectedSection = section;

        // Очистим предыдущее содержимое
        DynamicContentArea.Content = null;

        // Подгружаем нужный контрол
        IView newContent = section switch
        {
            "Sawmills" => new SawmillListView(_globalDataProvider, _sawmillProvider, _transactionProvider, _warehouseProvider, _repoDivisionSize, _toolsProvider, _employeesProvider, _divisionSyncHandler, _employeesSyncHandler),
            "Warehouses" => new WarehouseListView(),
            "Factories" => new FactoryListView(),
            "Stores" => new StoresListView(),
            "Mines" => new MinesListView(),
            _ => new Label { Text = "View not found", TextColor = Colors.Gray, HorizontalOptions = LayoutOptions.Center }
        };

        // Устанавливаем контент
        DynamicContentArea.Content = (Microsoft.Maui.Controls.View?)newContent;
    }
}