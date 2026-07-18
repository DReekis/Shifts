using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface ISaleService
{
    Task<List<SaleModel>> GetSalesAsync(Guid businessId);
    Task<SaleModel?> GetSaleByIdAsync(Guid id);
    Task<SaleModel> SaveDraftAsync(SaleModel model);
    Task ConfirmAsync(Guid saleId);
    Task<List<string>> CheckOversoldItemsAsync(SaleModel model);
}
