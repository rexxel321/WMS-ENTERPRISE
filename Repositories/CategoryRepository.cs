using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly WmsDbContext _db;

    public CategoryRepository(WmsDbContext db) => _db = db;

    public Task<List<Category>> GetAllAsync() => _db.Categories.OrderBy(x => x.Name).ToListAsync();
    public Task<Category?> GetByIdAsync(int id) => _db.Categories.FirstOrDefaultAsync(x => x.CategoryId == id);

    public Task<bool> NameExistsAsync(string name, int? excludingId = null) =>
        _db.Categories.AnyAsync(x => x.Name == name && (!excludingId.HasValue || x.CategoryId != excludingId.Value));

    public async Task AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
    }
}
