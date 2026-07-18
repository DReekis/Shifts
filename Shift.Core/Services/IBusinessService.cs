using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IBusinessService
{
    Task<bool> HasAnyBusinessAsync();
    Task<List<BusinessModel>> GetBusinessesAsync();
    Task<BusinessModel> CreateBusinessAsync(string name, string? gstin, string? address, DateTime financialYearStartDate);
}
