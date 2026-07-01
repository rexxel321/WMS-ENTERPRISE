using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public class GoodsIssue
{
    public int IssueId { get; set; }

    [Required, StringLength(40)]
    public string IssueNumber { get; set; } = string.Empty;

    public DateTime IssueDate { get; set; } = DateTime.UtcNow;

    [Required, StringLength(120)]
    public string Department { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User? User { get; set; }
    public ICollection<GoodsIssueDetail> Details { get; set; } = new List<GoodsIssueDetail>();
}
