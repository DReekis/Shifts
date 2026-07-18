using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Shift.Core.Models;

public partial class ItemModel : ObservableObject
{
    public Guid Id { get; set; }
    public Guid BusinessId { get; set; }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private ItemBehavior _behavior = ItemBehavior.Stock;

    [ObservableProperty]
    private string _baseUnit = string.Empty;

    [ObservableProperty]
    private ObservableCollection<UnitConversionModel> _conversions = new();

    public string StockDisplay => Behavior == ItemBehavior.Stock ? "0" : "—";
}
