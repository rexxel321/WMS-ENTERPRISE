using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly WmsDbContext _db;

    public TransactionRepository(WmsDbContext db) => _db = db;

    public Task<List<StockMovement>> GetRecentMovementsAsync(int count) =>
        _db.StockMovements.Include(x => x.Item)
            .OrderByDescending(x => x.TransactionDate)
            .Take(count)
            .ToListAsync();

    public Task<List<StockMovement>> GetMovementsAsync(DateTime from, DateTime to) =>
        _db.StockMovements.Include(x => x.Item)
            .Where(x => x.TransactionDate.Date >= from.Date && x.TransactionDate.Date <= to.Date)
            .OrderByDescending(x => x.TransactionDate)
            .ToListAsync();
}
