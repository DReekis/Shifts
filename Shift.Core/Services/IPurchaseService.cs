using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IPurchaseService
{
    Task<List<PurchaseModel>> GetPurchasesAsync(Guid businessId);
    Task<PurchaseModel?> GetPurchaseByIdAsync(Guid id);
    Task<PurchaseModel> SaveDraftAsync(PurchaseModel model);
    Task ConfirmAsync(Guid purchaseId);
}
