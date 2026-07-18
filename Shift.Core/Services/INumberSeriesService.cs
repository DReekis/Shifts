using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface INumberSeriesService
{
    Task<string> GetNextNumberAsync(Guid businessId, DocumentType documentType);
    Task<List<NumberSeriesModel>> GetAllSeriesAsync(Guid businessId);
    Task UpdateSeriesAsync(NumberSeriesModel model);
}
