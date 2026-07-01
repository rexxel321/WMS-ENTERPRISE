using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Services;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class ReportController : Controller
{
    private readonly IReportService _reports;

    public ReportController(IReportService reports) => _reports = reports;

    public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
    {
        var from = fromDate ?? DateTime.Today.AddMonths(-1);
        var to = toDate ?? DateTime.Today;
        return View(await _reports.BuildReportAsync(from, to));
    }

    public async Task<IActionResult> InventoryExcel()
    {
        var bytes = await _reports.ExportInventoryExcelAsync();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "inventory-report.xlsx");
    }

    public async Task<IActionResult> StockMovementPdf(DateTime? fromDate, DateTime? toDate)
    {
        var from = fromDate ?? DateTime.Today.AddMonths(-1);
        var to = toDate ?? DateTime.Today;
        var bytes = await _reports.ExportStockMovementPdfAsync(from, to);
        return File(bytes, "application/pdf", "stock-movement-report.pdf");
    }
}
