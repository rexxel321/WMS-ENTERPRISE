using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WarehouseManagementSystem.ViewModels;

public class StockTransferViewModel
{
    [Required]
    public int ItemId { get; set; }

    [Required, StringLength(40)]
    public string SourceLocation { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string DestinationLocation { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    public string? Notes { get; set; }
    public DateTime TransferDate { get; set; } = DateTime.Today;

    public IEnumerable<SelectListItem> Items { get; set; } = [];
}
