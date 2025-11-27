using BusinessSharkClient.Data.Entities;
using BusinessSharkClient.Logic;
using BusinessSharkClient.Logic.Models;

namespace BusinessSharkClient.Pages;

public partial class ProductDefinitionPage : ContentPage
{
    public ProductDefinitionEntity CurrentProduct { get; set; }

    private readonly GlobalDataProvider _globalDataProvider;

    public ProductDefinitionPage(ProductDefinitionEntity product, GlobalDataProvider globalDataProvider)
    {
        InitializeComponent();
        _globalDataProvider = globalDataProvider;
        CurrentProduct = AddDataToComponents(product, globalDataProvider);

        if (!CurrentProduct.ComponentUnits.Any())
        {
            ComponentHeader.IsVisible = false;
        }

        // Set the BindingContext of the page to the product
        // This makes all the {Binding ...} expressions in XAML work
        this.BindingContext = CurrentProduct;
    }

    public ProductDefinitionEntity AddDataToComponents(ProductDefinitionEntity product, GlobalDataProvider globalDataProvider)
    {
        foreach (var component in product.ComponentUnits)
        {
            if (string.IsNullOrEmpty(component.Name))
            {
                var detailedComponent = globalDataProvider.ProductDefinitions
                    .FirstOrDefault(p => p.Id == component.Id);
                if (detailedComponent != null)
                {
                    component.Name = detailedComponent.Name;
                    component.Icon = detailedComponent.Icon;
                }
            }
        }
        return product;
    }

    /// <summary>
    /// Handles the click event for the custom back button.
    /// Navigates to the previous page in the stack.
    /// </summary>
    private async void OnBackButtonClicked(object sender, System.EventArgs e)
    {
        try
        {
            // Check if we can go back
            if (Navigation.NavigationStack.Count > 1)
            {
                await Navigation.PopAsync();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
        }
    }

    /// <summary>
    /// Handles the selection of a component from the CollectionView.
    /// Navigates to a new instance of this same page, passing the selected component.
    /// </summary>
    private async void OnComponentSelected(object sender, SelectionChangedEventArgs e)
    {
        // Get the selected component (which is also a Product)
        if (e.CurrentSelection.FirstOrDefault() is ComponentUnitEntity selectedComponent)
        {
            // Navigate to a new ProductDetailPage, passing the selected component
            // This creates the drill-down behavior you wanted

            var definition = _globalDataProvider.ProductDefinitions.FirstOrDefault(p => p.Id == selectedComponent.ProductDefinitionId);
            if (definition != null)
            {
                await Navigation.PushAsync(new ProductDefinitionPage(definition, _globalDataProvider));
            }

            // Deselect the item in the list
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}