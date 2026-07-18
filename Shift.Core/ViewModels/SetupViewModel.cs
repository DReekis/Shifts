using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class SetupViewModel : ObservableObject
{
    private readonly IBusinessService _businessService;
    private readonly IBusinessContext _businessContext;

    public SetupViewModel(IBusinessService businessService, IBusinessContext businessContext)
    {
        _businessService = businessService;
        _businessContext = businessContext;
        FinancialYearStartDate = new DateTime(DateTime.Now.Year, 4, 1);
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsStep1Visible))]
    [NotifyPropertyChangedFor(nameof(IsStep2Visible))]
    private int _currentStep = 1;

    public bool IsStep1Visible => CurrentStep == 1;
    public bool IsStep2Visible => CurrentStep == 2;

    [ObservableProperty]
    private string _businessName = string.Empty;

    [ObservableProperty]
    private string _gstin = string.Empty;

    [ObservableProperty]
    private string _address = string.Empty;

    [ObservableProperty]
    private DateTimeOffset _financialYearStartDate;

    public event EventHandler? SetupCompleted;

    [RelayCommand]
    private void NextStep()
    {
        if (CurrentStep == 1 && string.IsNullOrWhiteSpace(BusinessName))
            return;
            
        if (CurrentStep < 3)
            CurrentStep++;
    }

    [RelayCommand]
    private void PreviousStep()
    {
        if (CurrentStep > 1)
            CurrentStep--;
    }

    [RelayCommand]
    private async Task FinishSetupAsync()
    {
        var business = await _businessService.CreateBusinessAsync(
            BusinessName, 
            string.IsNullOrWhiteSpace(Gstin) ? null : Gstin, 
            string.IsNullOrWhiteSpace(Address) ? null : Address, 
            FinancialYearStartDate.Date);

        await _businessContext.SetActiveBusinessAsync(business);
        
        SetupCompleted?.Invoke(this, EventArgs.Empty);
    }
}
