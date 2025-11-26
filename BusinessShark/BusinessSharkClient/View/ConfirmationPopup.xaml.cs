using BusinessSharkClient.Logic.Models;
using Syncfusion.Maui.Popup;

namespace BusinessSharkClient.View;

public partial class ConfirmationPopup : SfPopup
{
    public ConfirmationDataModel DataModel { get; } = new ConfirmationDataModel();

    // Use TaskCompletionSource to await the user's choice
    private TaskCompletionSource<bool>? _tcs;

    public ConfirmationPopup()
    {
        InitializeComponent();

        // Subscribe to Closed to handle taps outside the window
        this.Closed += OnPopupClosed;
    }

    /// <summary>
    /// Method to show the popup and configure its text
    /// </summary>
    public async Task<bool> ShowConfirmationAsync(string title = "Are you sure?", string message = "This action cannot be undone.", string yesText = "Yes",
        string noText = "No")
    {
        // Reset the previous task if it existed
        _tcs = new TaskCompletionSource<bool>();

        // Configure UI (Finding elements inside DataTemplate is not always simple,
        // so it's better to use BindingContext or simple properties,
        // but for simplicity we'll change properties directly via x:Name if the template is loaded).
        // IMPORTANT: In SfPopup, content inside a DataTemplate is lazy.
        // The simplest approach is to pass data via BindingContext.


        DataModel.Title = title;
        DataModel.Message = message;
        DataModel.YesText = yesText;
        DataModel.NoText = noText;

        this.BindingContext = DataModel;
        // For bindings in XAML, change Label Text="{Binding Title}", etc.
        // But for quick access, if the DataTemplate is already initialized:
        // (This code works if ContentTemplate is not used, and only Content is used.
        //  If ContentTemplate is used, prefer the MVVM binding above).

        this.Show();

        // Wait until the user presses a button
        return await _tcs.Task;
    }

    private void OnYesClicked(object? sender, EventArgs e)
    {
        ClosePopup(true);
    }

    private void OnNoClicked(object? sender, EventArgs e)
    {
        ClosePopup(false);
    }

    // Handle closing (e.g., when pressing Back or tapping outside the window)
    private void OnPopupClosed(object? sender, EventArgs e)
    {
        // If the popup was closed and no explicit choice was made (via buttons), treat it as "No"
        if (_tcs is { Task.IsCompleted: false })
        {
            _tcs.TrySetResult(false);
        }
    }

    private void ClosePopup(bool result)
    {
        if (_tcs is { Task.IsCompleted: false })
        {
            _tcs.TrySetResult(result);
        }

        this.IsOpen = false; // Or this.Dismiss();
    }
}