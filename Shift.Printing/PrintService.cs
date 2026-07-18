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
        var document = new ReceiptDocument(purchase, business, party);
        return document.GeneratePdf();
    }
}
