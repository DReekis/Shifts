using CommunityToolkit.Mvvm.ComponentModel;

namespace Shift.Core.Models;

public partial class UnitConversionModel : ObservableObject
{
    [ObservableProperty]
    private string _targetUnit = string.Empty;

    [ObservableProperty]
    private double _multiplier = 1.0;
}
