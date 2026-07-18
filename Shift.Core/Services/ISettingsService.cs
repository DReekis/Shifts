using System;
using System.Threading.Tasks;

namespace Shift.Core.Services;

public interface ISettingsService
{
    Task<Guid?> GetLastActiveBusinessIdAsync();
    Task SetLastActiveBusinessIdAsync(Guid? businessId);
}
