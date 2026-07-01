using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public interface IItemRepository
{
    Task<List<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(int id);
    Task<bool> CodeExistsAsync(string itemCode, int? excludingId = null);
    Task AddAsync(Item item);
    Task UpdateAsync(Item item);
    Task DeleteAsync(Item item);
}
