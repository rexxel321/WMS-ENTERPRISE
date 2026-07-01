using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public class GoodsReceipt
{
    public int ReceiptId { get; set; }

    [Required, StringLength(40)]
    public string ReceiptNumber { get; set; } = string.Empty;

    public DateTime ReceiptDate { get; set; } = DateTime.UtcNow;
    public int SupplierId { get; set; }
    public int UserId { get; set; }

    public Supplier? Supplier { get; set; }
    public User? User { get; set; }
    public ICollection<GoodsReceiptDetail> Details { get; set; } = new List<GoodsReceiptDetail>();
}
