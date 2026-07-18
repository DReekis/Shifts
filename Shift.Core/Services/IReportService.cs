using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IReportService
{
    Task<List<RegisterReportLineModel>> GetPurchaseRegisterAsync(Guid businessId, DateTimeOffset startDate, DateTimeOffset endDate);
    Task<List<RegisterReportLineModel>> GetSalesRegisterAsync(Guid businessId, DateTimeOffset startDate, DateTimeOffset endDate);
    Task<List<OutstandingReportLineModel>> GetOutstandingByPartyAsync(Guid businessId, DateTimeOffset endDate);
    Task<List<StockSummaryLineModel>> GetStockSummaryAsync(Guid businessId, DateTimeOffset startDate, DateTimeOffset endDate);
}
