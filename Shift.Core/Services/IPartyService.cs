using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IPartyService
{
    Task<List<PartyModel>> GetPartiesAsync(Guid businessId);
    Task<PartyModel?> GetPartyByIdAsync(Guid id);
    Task<PartyModel> CreatePartyAsync(PartyModel model);
    Task UpdatePartyAsync(PartyModel model);
    Task DeletePartyAsync(Guid id);
}
