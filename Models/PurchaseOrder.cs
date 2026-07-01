using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public enum PurchaseOrderStatus
{
    Pending,
    Approved,
    Received,
    Cancelled
}

public class PurchaseOrder
{
    public int PurchaseOrderId { get; set; }

    [Required, StringLength(40)]
    public string OrderNumber { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpectedDate { get; set; }
    public int SupplierId { get; set; }
    public int UserId { get; set; }
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Pending;

    [StringLength(480)]
    public string? Notes { get; set; }

    public Supplier? Supplier { get; set; }
    public User? User { get; set; }
    public ICollection<PurchaseOrderDetail> Details { get; set; } = new List<PurchaseOrderDetail>();
}

public class PurchaseOrderDetail
{
    public int PurchaseOrderDetailId { get; set; }
    public int PurchaseOrderId { get; set; }
    public int ItemId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal ReceivedQuantity { get; set; }

    public PurchaseOrder? PurchaseOrder { get; set; }
    public Item? Item { get; set; }
}
