using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly WmsDbContext _db;

    public SupplierRepository(WmsDbContext db) => _db = db;

    public Task<List<Supplier>> GetAllAsync() => _db.Suppliers.OrderBy(x => x.SupplierName).ToListAsync();
    public Task<Supplier?> GetByIdAsync(int id) => _db.Suppliers.FirstOrDefaultAsync(x => x.SupplierId == id);

    public async Task AddAsync(Supplier supplier)
    {
        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Supplier supplier)
    {
        _db.Suppliers.Update(supplier);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Supplier supplier)
    {
        _db.Suppliers.Remove(supplier);
        await _db.SaveChangesAsync();
    }
}
