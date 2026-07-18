using System;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IBusinessContext
{
    Guid? ActiveBusinessId { get; }
    BusinessModel? ActiveBusiness { get; }
    
    event EventHandler? ActiveBusinessChanged;

    Task InitializeAsync();
    Task SetActiveBusinessAsync(BusinessModel business);
}
