using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.ViewModels;

public class PurchaseOrderViewModel
{
    public int PurchaseOrderId { get; set; }

    [Required]
    public int SupplierId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Today;
    public DateTime? ExpectedDate { get; set; }

    [StringLength(480)]
    public string? Notes { get; set; }

    public List<POLineViewModel> Lines { get; set; } = [new()];
    public IEnumerable<SelectListItem> Suppliers { get; set; } = [];
    public IEnumerable<SelectListItem> Items { get; set; } = [];
}

public class POLineViewModel
{
    [Required]
    public int ItemId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }
}
