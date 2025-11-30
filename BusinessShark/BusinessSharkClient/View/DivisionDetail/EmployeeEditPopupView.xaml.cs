using BusinessSharkShared.Helpers;
using Syncfusion.Maui.Buttons;
using Syncfusion.Maui.Inputs;
using Syncfusion.Maui.Popup;
using static System.Net.Mime.MediaTypeNames;

namespace BusinessSharkClient.View.DivisionDetail;

public partial class EmployeeEditPopupView : SfPopup
{
    public double EmployeeSkillLevel { get; set; }

    private double CurrentEmployeeSkillLevel { get; set; }
    private TaskCompletionSource<bool>? _tcs;


    //HEADER PROPERTY
    public static readonly BindableProperty HeaderProperty =
        BindableProperty.Create(nameof(Header), typeof(string), typeof(DivisionDetailEditPopupView));

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    // EMPLOYEE QUANTITY PROPERTY
    public static readonly BindableProperty EmployeesQuantityProperty =
        BindableProperty.Create(nameof(EmployeesQuantity), typeof(int), typeof(DivisionDetailEditPopupView));

    public int EmployeesQuantity 
    {
        get => (int)GetValue(EmployeesQuantityProperty);
        set => SetValue(EmployeesQuantityProperty, value);
    }

    // CURRENT EMPLOYEE QUANTITY PROPERTY
    public static readonly BindableProperty CurrentEmployeeQuantityProperty =
        BindableProperty.Create(nameof(CurrentEmployeeQuantity), typeof(int), typeof(DivisionDetailEditPopupView));

    public int CurrentEmployeeQuantity
    {
        get => (int)GetValue(CurrentEmployeeQuantityProperty);
        set => SetValue(CurrentEmployeeQuantityProperty, value);
    }

    // MAX EMPLOYEE QUANTITY PROPERTY
    public static readonly BindableProperty MaxEmployeeQuantityProperty =
        BindableProperty.Create(nameof(MaxEmployeeQuantity), typeof(int), typeof(DivisionDetailEditPopupView));

    public int MaxEmployeeQuantity
    {
        get => (int)GetValue(MaxEmployeeQuantityProperty);
        set => SetValue(MaxEmployeeQuantityProperty, value);
    }

    // EMPLOYEE QUALIFICATION
    public static readonly BindableProperty EmployeeQualificationProperty =
        BindableProperty.Create(nameof(EmployeeQualification), typeof(double), typeof(DivisionDetailEditPopupView));

    public double EmployeeQualification
    {
        get => (double)GetValue(EmployeeQualificationProperty);
        set => SetValue(EmployeeQualificationProperty, value);
    }

    // CURRENT EMPLOYEE QUALIFICATION
    public static readonly BindableProperty CurrentEmployeeQualificationProperty =
        BindableProperty.Create(nameof(CurrentEmployeeQualification), typeof(double), typeof(DivisionDetailEditPopupView));

    public double CurrentEmployeeQualification
    {
        get => (double)GetValue(CurrentEmployeeQualificationProperty);
        set => SetValue(CurrentEmployeeQualificationProperty, value);
    }

    // CITY EMPLOYEE QUALIFICATION
    public static readonly BindableProperty CityEmployeeQualificationProperty =
        BindableProperty.Create(nameof(CityEmployeeQualification), typeof(double), typeof(DivisionDetailEditPopupView));

    public double CityEmployeeQualification
    {
        get => (double)GetValue(CityEmployeeQualificationProperty);
        set => SetValue(CityEmployeeQualificationProperty, value);
    }


    // EMPLOYEE SALARY
    public static readonly BindableProperty EmployeeSalaryProperty =
        BindableProperty.Create(nameof(EmployeeSalary), typeof(double), typeof(DivisionDetailEditPopupView));

    public double EmployeeSalary
    {
        get => (double)GetValue(EmployeeSalaryProperty);
        set => SetValue(EmployeeSalaryProperty, value);
    }

    // CITY EMPLOYEE SALARY
    public static readonly BindableProperty CityEmployeeSalaryProperty =
        BindableProperty.Create(nameof(CityEmployeeSalary), typeof(double), typeof(DivisionDetailEditPopupView));

    public double CityEmployeeSalary
    {
        get => (double)GetValue(CityEmployeeSalaryProperty);
        set => SetValue(CityEmployeeSalaryProperty, value);
    }

    // Target Qualification
    public static readonly BindableProperty TargetQualificationProperty =
        BindableProperty.Create(nameof(TargetQualification), typeof(double), typeof(DivisionDetailEditPopupView));

    public double TargetQualification
    {
        get => (double)GetValue(TargetQualificationProperty);
        set => SetValue(TargetQualificationProperty, value);
    }

    // Training Cost Per Day
    public static readonly BindableProperty TrainingCostPerDayProperty =
        BindableProperty.Create(nameof(TrainingCostPerDay), typeof(double), typeof(DivisionDetailEditPopupView));

    public double TrainingCostPerDay
    {
        get => (double)GetValue(TrainingCostPerDayProperty);
        set => SetValue(TrainingCostPerDayProperty, value);
    }

    // Full Training Cost
    public static readonly BindableProperty FullTrainingCostProperty =
        BindableProperty.Create(nameof(FullTrainingCost), typeof(double), typeof(DivisionDetailEditPopupView));

    public double FullTrainingCost
    {
        get => (double)GetValue(FullTrainingCostProperty);
        set => SetValue(FullTrainingCostProperty, value);
    }

    // Is Check Training 1 Day
    public static readonly BindableProperty IsCheckTraining1DayProperty =
        BindableProperty.Create(nameof(IsCheckTraining1Day), typeof(bool), typeof(DivisionDetailEditPopupView));

    public bool IsCheckTraining1Day
    {
        get => (bool)GetValue(IsCheckTraining1DayProperty);
        set => SetValue(IsCheckTraining1DayProperty, value);
    }

    // Is Check Training 2 Days
    public static readonly BindableProperty IsCheckTraining2DaysProperty =
        BindableProperty.Create(nameof(IsCheckTraining2Days), typeof(bool), typeof(DivisionDetailEditPopupView));

    public bool IsCheckTraining2Days
    {
        get => (bool)GetValue(IsCheckTraining2DaysProperty);
        set => SetValue(IsCheckTraining2DaysProperty, value);
    }

    // Is Check Training 3 Days
    public static readonly BindableProperty IsCheckTraining3DaysProperty =
        BindableProperty.Create(nameof(IsCheckTraining3Days), typeof(bool), typeof(DivisionDetailEditPopupView));

    public bool IsCheckTraining3Days
    {
        get => (bool)GetValue(IsCheckTraining3DaysProperty);
        set => SetValue(IsCheckTraining3DaysProperty, value);
    }

    // Is Check Training 4 Days
    public static readonly BindableProperty IsCheckTraining4DaysProperty =
        BindableProperty.Create(nameof(IsCheckTraining4Days), typeof(bool), typeof(DivisionDetailEditPopupView));

    public bool IsCheckTraining4Days
    {
        get => (bool)GetValue(IsCheckTraining4DaysProperty);
        set => SetValue(IsCheckTraining4DaysProperty, value);
    }

    // Is Check Training 5 Days
    public static readonly BindableProperty IsCheckTraining5DaysProperty =
        BindableProperty.Create(nameof(IsCheckTraining5Days), typeof(bool), typeof(DivisionDetailEditPopupView));

    public bool IsCheckTraining5Days
    {
        get => (bool)GetValue(IsCheckTraining5DaysProperty);
        set => SetValue(IsCheckTraining5DaysProperty, value);
    }

    public EmployeeEditPopupView()
	{
        InitializeComponent();
	}

    public new async Task<bool> ShowAsync(int trainingDays)
    {
        CurrentEmployeeSkillLevel = EmployeeSkillLevel;
        CurrentEmployeeQualification = EmployeeQualification;

        // Reset the previous task if it existed
        _tcs = new TaskCompletionSource<bool>();

        if (trainingDays > 0)
        {
            switch (trainingDays)
            {
                case 1:
                    IsCheckTraining1Day = true;
                    break;
                case 2:
                    IsCheckTraining2Days = true;
                    break;
                case 3:
                    IsCheckTraining3Days = true;
                    break;
                case 4:
                    IsCheckTraining4Days = true;
                    break;
                case 5:
                    IsCheckTraining5Days = true;
                    break;
            }

            FullTrainingCost = trainingDays * TrainingCostPerDay;
        }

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
            if (page != null) await page.DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
            // Optionally, handle the case where page is null (e.g., log or ignore)

        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        IsOpen = false;
    }

    private void Training_StateChanged(object? sender, StateChangedEventArgs e)
    {
        EmployeeRecalculation(GetTrainingDays(), EmployeeSalary, EmployeesQuantity);
    }

    private void Salary_OnValueChanged(object? sender, NumericEntryValueChangedEventArgs e)
    {
        if (e.NewValue != null)
        {
            EmployeeRecalculation(GetTrainingDays(), EmployeeSalary, EmployeesQuantity);
        }
    }

    private void Quantity_OnValueChanged(object? sender, NumericEntryValueChangedEventArgs e)
    {
        if (e.NewValue != null)
        {
            if (EmployeesQuantity > CurrentEmployeeQuantity)
            {
                EmployeeSkillLevel = MixSkillLevel(CurrentEmployeeQuantity, CurrentEmployeeSkillLevel,
                    EmployeesQuantity - CurrentEmployeeQuantity, CityEmployeeQualification);
            }
            else if (EmployeesQuantity == 0)
            {
                EmployeeSkillLevel = 0;
            }
            else
            {
                EmployeeSkillLevel = CurrentEmployeeSkillLevel;
            }

            EmployeeRecalculation(GetTrainingDays(), EmployeeSalary, EmployeesQuantity);
        }
    }


    private void EmployeeRecalculation(int days, double salary, int empQuantity)
    {
        var percentSalary = QualificationHelper.CalculateSalaryEfficiency(salary, CityEmployeeSalary);
        EmployeeQualification = EmployeeSkillLevel * percentSalary;

        if (days > 0)
        {
            var addedComplexityCoefficient = EmployeeSkillLevel / CurrentEmployeeSkillLevel;

            var adjustedPercent = (percentSalary < 1 ? 1 : percentSalary);
            TrainingCostPerDay = (CityEmployeeSalary * addedComplexityCoefficient) * empQuantity * adjustedPercent;
            FullTrainingCost = days * TrainingCostPerDay;

            TargetQualification = QualificationHelper.GrowQualificationIterative(EmployeeSkillLevel, days) * percentSalary;
        }
        else
        {
            TrainingCostPerDay = 0;
            FullTrainingCost = 0;
            TargetQualification = 0;
        }
    }

    public int GetTrainingDays()
    {
        if (IsCheckTraining1Day) return 1;
        if (IsCheckTraining2Days) return 2;
        if (IsCheckTraining3Days) return 3;
        if (IsCheckTraining4Days) return 4;
        if (IsCheckTraining5Days) return 5;

        return 0;
    }

    private void StopTraining_OnClicked(object? sender, EventArgs e)
    {
        IsCheckTraining1Day = false;
        IsCheckTraining2Days = false;
        IsCheckTraining3Days = false;
        IsCheckTraining4Days = false;
        IsCheckTraining5Days = false;
        EmployeeRecalculation(GetTrainingDays(), EmployeeSalary, EmployeesQuantity);
    }

    internal static double MixSkillLevel(double currentQuantity, double currentSkillLevel, double addedQuantity, double addedSkillLevel)
    {
        double totalWeight = currentQuantity + addedQuantity;
        if (totalWeight == 0) return 0;

        double weightedSum = currentSkillLevel * currentQuantity + addedSkillLevel * addedQuantity;
        return weightedSum / totalWeight;
    }
}