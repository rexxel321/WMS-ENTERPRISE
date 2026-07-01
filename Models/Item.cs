using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public class Item
{
    public int ItemId { get; set; }

    [Required, StringLength(40)]
    public string ItemCode { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string ItemName { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    [Required, StringLength(20)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal CurrentStock { get; set; }

    [Range(0, double.MaxValue)]
    public decimal MinimumStock { get; set; }

    [Required, StringLength(40)]
    public string RackLocation { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Category? Category { get; set; }
    public bool IsLowStock => CurrentStock <= MinimumStock;
    public ICollection<GoodsReceiptDetail> GoodsReceiptDetails { get; set; } = new List<GoodsReceiptDetail>();
    public ICollection<GoodsIssueDetail> GoodsIssueDetails { get; set; } = new List<GoodsIssueDetail>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
