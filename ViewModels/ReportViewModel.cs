using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.ViewModels;

public class ReportViewModel
{
    public DateTime FromDate { get; set; } = DateTime.Today.AddMonths(-1);
    public DateTime ToDate { get; set; } = DateTime.Today;
    public IReadOnlyList<Item> Items { get; set; } = [];
    public IReadOnlyList<StockMovement> Movements { get; set; } = [];
    public IReadOnlyList<Supplier> Suppliers { get; set; } = [];
}
