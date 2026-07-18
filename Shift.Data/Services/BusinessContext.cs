using System;
using System.Linq;
using System.Threading.Tasks;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Data.Services;

public class BusinessContext : IBusinessContext
{
    private readonly ISettingsService _settingsService;
    private readonly IBusinessService _businessService;

    public Guid? ActiveBusinessId { get; private set; }
    public BusinessModel? ActiveBusiness { get; private set; }

    public event EventHandler? ActiveBusinessChanged;

    public BusinessContext(ISettingsService settingsService, IBusinessService businessService)
    {
        _settingsService = settingsService;
        _businessService = businessService;
    }

    public async Task InitializeAsync()
    {
        var lastId = await _settingsService.GetLastActiveBusinessIdAsync();
        var businesses = await _businessService.GetBusinessesAsync();
        
        if (businesses.Any())
        {
            var target = businesses.FirstOrDefault(b => b.Id == lastId) ?? businesses.First();
            await SetActiveBusinessAsync(target);
        }
    }

    public async Task SetActiveBusinessAsync(BusinessModel business)
    {
        ActiveBusiness = business;
        ActiveBusinessId = business.Id;
        
        await _settingsService.SetLastActiveBusinessIdAsync(business.Id);
        
        ActiveBusinessChanged?.Invoke(this, EventArgs.Empty);
    }
}
