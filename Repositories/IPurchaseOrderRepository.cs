using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories;

public interface IPurchaseOrderRepository
{
    Task<List<PurchaseOrder>> GetAllAsync();
    Task<PurchaseOrder?> GetByIdAsync(int id);
    Task AddAsync(PurchaseOrder order);
    Task UpdateAsync(PurchaseOrder order);
    Task DeleteAsync(PurchaseOrder order);
}
