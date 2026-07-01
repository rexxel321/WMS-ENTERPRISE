using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly WmsDbContext _db;

    public ItemRepository(WmsDbContext db) => _db = db;

    public Task<List<Item>> GetAllAsync() => _db.Items.OrderBy(x => x.ItemName).ToListAsync();
    public Task<Item?> GetByIdAsync(int id) => _db.Items.FirstOrDefaultAsync(x => x.ItemId == id);

    public Task<bool> CodeExistsAsync(string itemCode, int? excludingId = null) =>
        _db.Items.AnyAsync(x => x.ItemCode == itemCode && (!excludingId.HasValue || x.ItemId != excludingId.Value));

    public async Task AddAsync(Item item)
    {
        _db.Items.Add(item);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Item item)
    {
        _db.Items.Update(item);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Item item)
    {
        _db.Items.Remove(item);
        await _db.SaveChangesAsync();
    }
}
