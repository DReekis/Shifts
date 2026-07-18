using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Shift.Core.Models;

public partial class NumberSeriesModel : ObservableObject
{
    public Guid Id { get; set; }
    public Guid BusinessId { get; set; }
    public DocumentType DocumentType { get; set; }
    
    [ObservableProperty]
    private string? _prefix;
    
    [ObservableProperty]
    private string? _suffix;
    
    [ObservableProperty]
    private int _currentNumber;
    
    public Guid? FinancialYearId { get; set; }

    public string DocumentTypeDisplay => DocumentType.ToString();
}
