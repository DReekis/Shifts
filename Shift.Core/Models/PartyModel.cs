using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Shift.Core.Models;

public partial class PartyModel : ObservableObject
{
    public Guid Id { get; set; }
    public Guid BusinessId { get; set; }
    
    [ObservableProperty]
    private string _name = string.Empty;
    
    [ObservableProperty]
    private string? _phone;
    
    [ObservableProperty]
    private string? _address;
    
    [ObservableProperty]
    private List<PartyRole> _roles = new();

    public string RolesDisplay => string.Join(", ", Roles);
}
