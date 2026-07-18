using System;

namespace Shift.Core.Models;

public class RegisterReportLineModel
{
    public DateTimeOffset Date { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PartyName { get; set; } = string.Empty;
    public string Gstin { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string HSN { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal CgstAmount { get; set; }
    public decimal SgstAmount { get; set; }
    public decimal IgstAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string DateDisplay => Date.ToString("d");
    public string TaxableAmountDisplay => TaxableAmount.ToString("N2");
    public string CgstAmountDisplay => CgstAmount.ToString("N2");
    public string SgstAmountDisplay => SgstAmount.ToString("N2");
    public string IgstAmountDisplay => IgstAmount.ToString("N2");
    public string TotalAmountDisplay => TotalAmount.ToString("N2");
}

public class OutstandingReportLineModel
{
    public string PartyName { get; set; } = string.Empty;
    public string Gstin { get; set; } = string.Empty;
    public decimal MoneyToReceive { get; set; } // Debit balance
    public decimal MoneyToPay { get; set; } // Credit balance

    public string MoneyToReceiveDisplay => MoneyToReceive.ToString("N2");
    public string MoneyToPayDisplay => MoneyToPay.ToString("N2");
}

public class StockSummaryLineModel
{
    public string ItemName { get; set; } = string.Empty;
    public string BaseUnit { get; set; } = string.Empty;
    
    public decimal OpeningQuantity { get; set; }
    public decimal OpeningValue { get; set; }
    
    public decimal InwardQuantity { get; set; }
    public decimal InwardValue { get; set; }
    
    public decimal OutwardQuantity { get; set; }
    public decimal OutwardValue { get; set; }
    
    public decimal ClosingQuantity { get; set; }
    public decimal ClosingValue { get; set; }

    public string OpeningQuantityDisplay => OpeningQuantity.ToString("N2");
    public string OpeningValueDisplay => OpeningValue.ToString("C");
    public string InwardQuantityDisplay => InwardQuantity.ToString("N2");
    public string InwardValueDisplay => InwardValue.ToString("C");
    public string OutwardQuantityDisplay => OutwardQuantity.ToString("N2");
    public string OutwardValueDisplay => OutwardValue.ToString("C");
    public string ClosingQuantityDisplay => ClosingQuantity.ToString("N2");
    public string ClosingValueDisplay => ClosingValue.ToString("C");
}
