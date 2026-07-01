using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public enum TransactionType
{
    Receipt,
    Issue,
    Adjustment
}

public class StockMovement
{
    public int MovementId { get; set; }
    public int ItemId { get; set; }
    public TransactionType TransactionType { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    public decimal BalanceAfterTransaction { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    [StringLength(40)]
    public string TransactionNumber { get; set; } = string.Empty;

    [StringLength(40)]
    public string Location { get; set; } = string.Empty;

    [StringLength(30)]
    public string Status { get; set; } = "Completed";

    public Item? Item { get; set; }
}
