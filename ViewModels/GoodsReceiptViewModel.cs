using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WarehouseManagementSystem.ViewModels;

public class GoodsReceiptViewModel
{
    [Required]
    public int SupplierId { get; set; }

    public DateTime ReceiptDate { get; set; } = DateTime.Today;
    public List<TransactionLineViewModel> Lines { get; set; } = [new()];
    public IEnumerable<SelectListItem> Suppliers { get; set; } = [];
    public IEnumerable<SelectListItem> Items { get; set; } = [];
}

public class GoodsIssueViewModel
{
    [Required, StringLength(120)]
    public string Department { get; set; } = string.Empty;

    public DateTime IssueDate { get; set; } = DateTime.Today;
    public List<TransactionLineViewModel> Lines { get; set; } = [new()];
    public IEnumerable<SelectListItem> Items { get; set; } = [];
}

public class TransactionLineViewModel
{
    [Required]
    public int ItemId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }
}
