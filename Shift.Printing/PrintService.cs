using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Printing;

public class PrintService : IPrintService
{
    public PrintService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateReceiptPdf(PurchaseModel purchase, BusinessModel business, PartyModel party)
    {
        var document = new ReceiptDocument(
            "PURCHASE RECEIPT", 
            purchase.Number ?? "DRAFT", 
            purchase.Date, 
            purchase.TotalAmount, 
            purchase.Lines, 
            business, 
            party);
        return document.GeneratePdf();
    }

    public byte[] GenerateReceiptPdf(SaleModel sale, BusinessModel business, PartyModel party)
    {
        var document = new ReceiptDocument(
            "SALE INVOICE", 
            sale.Number ?? "DRAFT", 
            sale.Date, 
            sale.TotalAmount, 
            sale.Lines, 
            business, 
            party);
        return document.GeneratePdf();
    }
}
