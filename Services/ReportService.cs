using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.ViewModels;

namespace WarehouseManagementSystem.Services;

public class ReportService : IReportService
{
    private readonly WmsDbContext _db;

    public ReportService(WmsDbContext db) => _db = db;

    public async Task<ReportViewModel> BuildReportAsync(DateTime fromDate, DateTime toDate) => new()
    {
        FromDate = fromDate,
        ToDate = toDate,
        Items = await _db.Items.OrderBy(x => x.ItemName).ToListAsync(),
        Suppliers = await _db.Suppliers.Include(x => x.GoodsReceipts).OrderBy(x => x.SupplierName).ToListAsync(),
        Movements = await _db.StockMovements.Include(x => x.Item)
            .Where(x => x.TransactionDate.Date >= fromDate.Date && x.TransactionDate.Date <= toDate.Date)
            .OrderByDescending(x => x.TransactionDate)
            .ToListAsync()
    };

    public async Task<byte[]> ExportInventoryExcelAsync()
    {
        var items = await _db.Items.OrderBy(x => x.ItemName).ToListAsync();
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Inventory");
        sheet.Cell(1, 1).Value = "Item Code";
        sheet.Cell(1, 2).Value = "Item Name";
        sheet.Cell(1, 3).Value = "Category";
        sheet.Cell(1, 4).Value = "Stock";
        sheet.Cell(1, 5).Value = "Unit";
        sheet.Cell(1, 6).Value = "Location";
        sheet.Cell(1, 7).Value = "Status";
        sheet.Range(1, 1, 1, 7).Style.Font.Bold = true;

        for (var i = 0; i < items.Count; i++)
        {
            var row = i + 2;
            sheet.Cell(row, 1).Value = items[i].ItemCode;
            sheet.Cell(row, 2).Value = items[i].ItemName;
            sheet.Cell(row, 3).Value = items[i].Category?.Name ?? "-";
            sheet.Cell(row, 4).Value = items[i].CurrentStock;
            sheet.Cell(row, 5).Value = items[i].Unit;
            sheet.Cell(row, 6).Value = items[i].RackLocation;
            sheet.Cell(row, 7).Value = items[i].IsLowStock ? "Low Stock" : "Healthy";
        }

        sheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportStockMovementPdfAsync(DateTime fromDate, DateTime toDate)
    {
        var report = await BuildReportAsync(fromDate, toDate);
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(35);
                page.Size(PageSizes.A4);
                page.Header().Text("Stock Movement Report").FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn();
                        columns.RelativeColumn(2);
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    table.Header(header =>
                    {
                        foreach (var title in new[] { "Date", "Type", "Item", "Qty", "Balance" })
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text(title).SemiBold();
                        }
                    });

                    foreach (var movement in report.Movements)
                    {
                        table.Cell().Padding(5).Text(movement.TransactionDate.ToString("yyyy-MM-dd"));
                        table.Cell().Padding(5).Text(movement.TransactionType.ToString());
                        table.Cell().Padding(5).Text(movement.Item?.ItemName ?? "-");
                        table.Cell().Padding(5).Text(movement.Quantity.ToString("n2"));
                        table.Cell().Padding(5).Text(movement.BalanceAfterTransaction.ToString("n2"));
                    }
                });
                page.Footer().AlignRight().Text(x =>
                {
                    x.Span("Generated ");
                    x.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                });
            });
        }).GeneratePdf();
    }
}
