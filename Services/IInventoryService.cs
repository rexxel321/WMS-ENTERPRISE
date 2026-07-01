using WarehouseManagementSystem.ViewModels;

namespace WarehouseManagementSystem.Services;

public interface IInventoryService
{
    Task CreateReceiptAsync(GoodsReceiptViewModel model, int userId);
    Task CreateIssueAsync(GoodsIssueViewModel model, int userId);
    Task TransferAsync(StockTransferViewModel model, int userId);
}
