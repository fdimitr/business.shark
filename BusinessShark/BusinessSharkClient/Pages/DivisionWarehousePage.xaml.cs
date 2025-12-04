using System.Windows.Input;
using BusinessSharkClient.Logic;
using BusinessSharkClient.Logic.Models;
using BusinessSharkShared;

namespace BusinessSharkClient.Pages;

public partial class DivisionWarehousePage : ContentPage
{
    public ICommand UpdateModelCommand { get; }

    public DivisionWarehouseModel DivisionWarehouse { get; set; } = new();

    private readonly int _divisionId;
    private readonly DivisionWarehouseProvider _divisionWarehouseProvider;
    private readonly GlobalDataProvider _globalDataProvider;
    private readonly WarehouseType _warehouseType;


    public DivisionWarehousePage(DivisionWarehouseProvider divisionWarehouseProvider, GlobalDataProvider globalDataProvider, int divisionId, WarehouseType warehouseType)
	{
        _divisionId = divisionId;
        _divisionWarehouseProvider = divisionWarehouseProvider;
        _globalDataProvider = globalDataProvider;
        _warehouseType = warehouseType;

        InitializeComponent();
        Loaded += OnLoadingView;
        UpdateModelCommand = new Command(OnUpdateModelCommand);

        BindingContext = this;
        ProductsView.BindingContext = DivisionWarehouse;
    }

    private async void OnUpdateModelCommand(object obj)
    {
        try
        {
            var result = await _divisionWarehouseProvider.UpdatedDivisionWarehouseAsync(DivisionWarehouse);
            if (!result.Success && !string.IsNullOrEmpty(result.Message))
            {
                await DisplayAlert("Error", result.Message, "OK");
            }
            else
            {
                if (Navigation.NavigationStack.Count > 1)
                {
                    await Navigation.PopAsync();
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }

    private async void OnLoadingView(object? sender, EventArgs e)
    {
        try
        {
            var warehouse = await _divisionWarehouseProvider.GetDivisionWarehouseAsync(_divisionId, _warehouseType);
            DivisionWarehouse.DivisionWarehouseId = warehouse.DivisionWarehouseId;
            DivisionWarehouse.DivisionId = warehouse.DivisionId;
            DivisionWarehouse.WarehouseCapacity = warehouse.WarehouseCapacity;
            DivisionWarehouse.CurrentFilling = warehouse.CurrentFilling;

            DivisionWarehouse.Products.Clear();

            double totalOccupiedVolume = 0;
            foreach (var wProduct in warehouse.Products)
            {
                var definition = _globalDataProvider.ProductDefinitions.FirstOrDefault(pf=>pf.Id == wProduct.ProductDefinitionId);
                if (definition != null)
                {
                    wProduct.Name = definition.Name;
                    wProduct.ProductIcon = definition.Icon;
                    wProduct.Volume = (definition.Volume * wProduct.Quantity) / DivisionWarehouse.WarehouseCapacity;
                    totalOccupiedVolume += wProduct.Volume;
                }
                DivisionWarehouse.Products.Add(wProduct);
            }

            DivisionWarehouse.CurrentFilling = totalOccupiedVolume;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }
}