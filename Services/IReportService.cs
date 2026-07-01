using WarehouseManagementSystem.ViewModels;

namespace WarehouseManagementSystem.Services;

public interface IReportService
{
    Task<ReportViewModel> BuildReportAsync(DateTime fromDate, DateTime toDate);
    Task<byte[]> ExportInventoryExcelAsync();
    Task<byte[]> ExportStockMovementPdfAsync(DateTime fromDate, DateTime toDate);
}
