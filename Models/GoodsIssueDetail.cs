using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public class GoodsIssueDetail
{
    public int IssueDetailId { get; set; }
    public int IssueId { get; set; }
    public int ItemId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    public GoodsIssue? Issue { get; set; }
    public Item? Item { get; set; }
}
