using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public class PurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly WmsDbContext _db;

    public PurchaseOrderRepository(WmsDbContext db) => _db = db;

    public Task<List<PurchaseOrder>> GetAllAsync() =>
        _db.PurchaseOrders.Include(x => x.Supplier).Include(x => x.Details).ThenInclude(x => x.Item)
            .OrderByDescending(x => x.OrderDate).ToListAsync();

    public Task<PurchaseOrder?> GetByIdAsync(int id) =>
        _db.PurchaseOrders.Include(x => x.Supplier).Include(x => x.User)
            .Include(x => x.Details).ThenInclude(x => x.Item)
            .FirstOrDefaultAsync(x => x.PurchaseOrderId == id);

    public async Task AddAsync(PurchaseOrder order)
    {
        _db.PurchaseOrders.Add(order);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(PurchaseOrder order)
    {
        _db.PurchaseOrders.Update(order);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(PurchaseOrder order)
    {
        _db.PurchaseOrders.Remove(order);
        await _db.SaveChangesAsync();
    }
}
