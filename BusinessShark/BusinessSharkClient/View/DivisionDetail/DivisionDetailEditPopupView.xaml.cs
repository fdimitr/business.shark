using System.Windows.Input;
using BusinessSharkClient.Data.Entities;
using Syncfusion.Maui.Popup;

namespace BusinessSharkClient.View.DivisionDetail;

public partial class DivisionDetailEditPopupView : SfPopup
{
    // Use TaskCompletionSource to await the user's choice
    private TaskCompletionSource<bool>? _tcs;

    public static readonly BindableProperty HeaderProperty =
        BindableProperty.Create(nameof(Header), typeof(string), typeof(DivisionDetailEditPopupView));

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly BindableProperty SawmillNameProperty =
        BindableProperty.Create(nameof(SawmillName), typeof(string), typeof(DivisionDetailEditPopupView));

    public string SawmillName
    {
        get => (string)GetValue(SawmillNameProperty);
        set => SetValue(SawmillNameProperty, value);
    }

    public static readonly BindableProperty SizesProperty =
        BindableProperty.Create(nameof(Sizes), typeof(List<DivisionSizeEntity>), typeof(DivisionDetailEditPopupView));

    public List<DivisionSizeEntity> Sizes
    {
        get => (List<DivisionSizeEntity>)GetValue(SizesProperty);
        set => SetValue(SizesProperty, value);
    }

    public static readonly BindableProperty SelectedSizeProperty =
        BindableProperty.Create(nameof(SelectedSize), typeof(int), typeof(DivisionDetailEditPopupView));

    public int SelectedSize
    {
        get => (int)GetValue(SelectedSizeProperty);
        set => SetValue(SelectedSizeProperty, value);
    }

    public static readonly BindableProperty SelectedSizeItemProperty =
        BindableProperty.Create(nameof(SelectedSizeItem), typeof(DivisionSizeEntity), typeof(DivisionDetailEditPopupView));

    public DivisionSizeEntity SelectedSizeItem
    {
        get => (DivisionSizeEntity)GetValue(SelectedSizeItemProperty);
        set => SetValue(SelectedSizeItemProperty, value);
    }
    public DivisionDetailEditPopupView()
    {
        InitializeComponent();
    }

    public new async Task<bool> ShowAsync()
    {
        // Reset the previous task if it existed
        _tcs = new TaskCompletionSource<bool>();

        this.Show();

        // Wait until the user presses a button
        return await _tcs.Task;

    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await DivisionConfirmationPopup.ShowConfirmationAsync();
            if (_tcs is { Task.IsCompleted: false })
            {
                _tcs.TrySetResult(result);
            }

            IsOpen = !result;
        }
        catch (Exception ex)
        {
            // Use the Window property to get the current window and its Page, and null-check before calling DisplayAlert
            var page = Window?.Page;
            if (page != null)
            {
                await page.DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
            }
            // Optionally, handle the case where page is null (e.g., log or ignore)
        }
    }


    private void OnCancelClicked(object sender, EventArgs e)
    {
        // Просто закрываем
        if (_tcs is { Task.IsCompleted: false })
        {
            _tcs.TrySetResult(false);
        }

        IsOpen = false;
    }
}