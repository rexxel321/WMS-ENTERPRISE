using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public class GoodsReceiptDetail
{
    public int ReceiptDetailId { get; set; }
    public int ReceiptId { get; set; }
    public int ItemId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    public GoodsReceipt? Receipt { get; set; }
    public Item? Item { get; set; }
}
