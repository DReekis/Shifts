using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IPaymentService
{
    Task<List<OutstandingDocumentModel>> GetOutstandingDocumentsAsync(Guid businessId, Guid partyId);
    Task<List<MoneyAccountModel>> GetMoneyAccountsAsync(Guid businessId);
    Task SavePaymentAsync(Guid businessId, Guid partyId, Guid moneyAccountId, DocumentType type, DateTimeOffset date, List<OutstandingDocumentModel> allocations);
}
