using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Shift.Core.Models;

public partial class PurchaseModel : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BusinessId { get; set; }

    [ObservableProperty]
    private Guid _partyId;

    [ObservableProperty]
    private string _partyName = string.Empty;

    [ObservableProperty]
    private DateTimeOffset _date = DateTimeOffset.Now;

    [ObservableProperty]
    private string? _number;

    [ObservableProperty]
    private DocumentStatus _status = DocumentStatus.Draft;

    public ObservableCollection<TransactionLineModel> Lines { get; } = new();

    public decimal TotalAmount => Lines.Sum(l => l.Amount);

    public PurchaseModel()
    {
        Lines.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalAmount));
    }

    public string DateDisplay => Date.ToString("dd MMM yyyy");
    public string StatusDisplay => Status.ToString();
}
