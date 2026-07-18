using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Shift.Core.Models;

public partial class OutstandingDocumentModel : ObservableObject
{
    public Guid DocumentId { get; set; }
    public DocumentType Type { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTimeOffset Date { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PreviouslyAllocated { get; set; }
    public decimal RemainingAmount => TotalAmount - PreviouslyAllocated;
    public string DateDisplay => Date.ToString("dd MMM yyyy");
    public string TypeDisplay => $"{Type} #{Number}";

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private double _amountToAllocate;

    partial void OnIsSelectedChanged(bool value)
    {
        if (value && AmountToAllocate == 0)
        {
            AmountToAllocate = (double)RemainingAmount;
        }
        else if (!value)
        {
            AmountToAllocate = 0;
        }
    }

    partial void OnAmountToAllocateChanged(double value)
    {
        if (value > (double)RemainingAmount)
        {
            // Revert to max allowed if user types too much
            AmountToAllocate = (double)RemainingAmount;
        }
        else if (value > 0 && !IsSelected)
        {
            // Auto-check if they type an amount manually
            IsSelected = true;
        }
        else if (value == 0 && IsSelected)
        {
            // Auto-uncheck if they clear the amount
            IsSelected = false;
        }
    }
}
