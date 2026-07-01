using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public class Supplier
{
    public int SupplierId { get; set; }

    [Required, StringLength(160)]
    public string SupplierName { get; set; } = string.Empty;

    [StringLength(240)]
    public string Address { get; set; } = string.Empty;

    [StringLength(40)]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    public ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
