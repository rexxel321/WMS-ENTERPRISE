using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.ViewModels;

public class DashboardViewModel
{
    public int TotalItems { get; set; }
    public decimal TotalStock { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public decimal ReceivedToday { get; set; }
    public decimal IssuedToday { get; set; }
    public int LowStockCount { get; set; }
    public IReadOnlyList<StockMovement> RecentTransactions { get; set; } = [];
    public IReadOnlyList<ItemActivityViewModel> TopActiveItems { get; set; } = [];
    public IReadOnlyList<Item> LowStockItems { get; set; } = [];
    public string MonthlyReceiptSeries { get; set; } = "[]";
    public string MonthlyIssueSeries { get; set; } = "[]";
}

public class ItemActivityViewModel
{
    public string ItemName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal IncomingQuantity { get; set; }
    public decimal OutgoingQuantity { get; set; }
}
