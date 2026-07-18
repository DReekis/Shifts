using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Shift.Core.Models;

public partial class TransactionLineModel : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty]
    private Guid _itemId;

    [ObservableProperty]
    private string _itemName = string.Empty;

    [ObservableProperty]
    private double _quantity;

    [ObservableProperty]
    private string _unitName = string.Empty;

    [ObservableProperty]
    private double _rate;

    public decimal Amount => (decimal)(Quantity * Rate);

    protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.PropertyName == nameof(Quantity) || e.PropertyName == nameof(Rate))
        {
            OnPropertyChanged(nameof(Amount));
        }
    }
}
