using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IPrintService
{
    byte[] GenerateReceiptPdf(PurchaseModel purchase, BusinessModel business, PartyModel party);
    byte[] GenerateReceiptPdf(SaleModel sale, BusinessModel business, PartyModel party);
}
