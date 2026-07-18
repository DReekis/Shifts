using System.Linq;
using Microsoft.UI.Xaml.Controls;
using Shift.Core.Models;

namespace Shift.App.Views;

public sealed partial class PartyEditDialog : ContentDialog
{
    public PartyModel ViewModel { get; }

    public PartyEditDialog(PartyModel model)
    {
        ViewModel = model;
        this.InitializeComponent();
    }

    public bool IsFarmer
    {
        get => ViewModel.Roles.Contains(PartyRole.Farmer);
        set { if (value) AddRole(PartyRole.Farmer); else RemoveRole(PartyRole.Farmer); }
    }
    public bool IsSupplier
    {
        get => ViewModel.Roles.Contains(PartyRole.Supplier);
        set { if (value) AddRole(PartyRole.Supplier); else RemoveRole(PartyRole.Supplier); }
    }
    public bool IsCustomer
    {
        get => ViewModel.Roles.Contains(PartyRole.Customer);
        set { if (value) AddRole(PartyRole.Customer); else RemoveRole(PartyRole.Customer); }
    }
    public bool IsBroker
    {
        get => ViewModel.Roles.Contains(PartyRole.Broker);
        set { if (value) AddRole(PartyRole.Broker); else RemoveRole(PartyRole.Broker); }
    }
    public bool IsTransporter
    {
        get => ViewModel.Roles.Contains(PartyRole.Transporter);
        set { if (value) AddRole(PartyRole.Transporter); else RemoveRole(PartyRole.Transporter); }
    }
    public bool IsEmployee
    {
        get => ViewModel.Roles.Contains(PartyRole.Employee);
        set { if (value) AddRole(PartyRole.Employee); else RemoveRole(PartyRole.Employee); }
    }

    private void AddRole(PartyRole role)
    {
        if (!ViewModel.Roles.Contains(role))
        {
            ViewModel.Roles.Add(role);
            ViewModel.OnPropertyChanged(nameof(ViewModel.RolesDisplay));
        }
    }

    private void RemoveRole(PartyRole role)
    {
        if (ViewModel.Roles.Contains(role))
        {
            ViewModel.Roles.Remove(role);
            ViewModel.OnPropertyChanged(nameof(ViewModel.RolesDisplay));
        }
    }
}
