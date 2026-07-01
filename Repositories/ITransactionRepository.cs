using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public interface ITransactionRepository
{
    Task<List<StockMovement>> GetRecentMovementsAsync(int count);
    Task<List<StockMovement>> GetMovementsAsync(DateTime from, DateTime to);
}
