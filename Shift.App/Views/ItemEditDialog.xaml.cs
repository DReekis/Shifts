using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Shift.Core.Models;

namespace Shift.App.Views;

public sealed partial class ItemEditDialog : ContentDialog
{
    public ItemModel ViewModel { get; }

    public ItemEditDialog(ItemModel model)
    {
        ViewModel = model;
        this.InitializeComponent();
    }

    private void AddConversion_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.Conversions.Add(new UnitConversionModel());
    }
}
