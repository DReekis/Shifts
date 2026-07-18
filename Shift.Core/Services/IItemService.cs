using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IItemService
{
    Task<List<ItemModel>> GetItemsAsync(Guid businessId);
    Task<ItemModel?> GetItemByIdAsync(Guid id);
    Task<ItemModel> CreateItemAsync(ItemModel model);
    Task UpdateItemAsync(ItemModel model);
    Task DeleteItemAsync(Guid id);
}
