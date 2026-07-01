using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;
using WarehouseManagementSystem.ViewModels;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly WmsDbContext _db;
    private readonly ITransactionRepository _transactions;

    public DashboardController(WmsDbContext db, ITransactionRepository transactions)
    {
        _db = db;
        _transactions = transactions;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var items = await _db.Items.ToListAsync();
        var movements = await _db.StockMovements.Include(x => x.Item).ToListAsync();
        var receiptSeries = Enumerable.Range(1, 12)
            .Select(month => movements.Where(x => x.TransactionDate.Month == month && x.TransactionType == TransactionType.Receipt).Sum(x => x.Quantity))
            .ToList();
        var issueSeries = Enumerable.Range(1, 12)
            .Select(month => movements.Where(x => x.TransactionDate.Month == month && x.TransactionType == TransactionType.Issue).Sum(x => x.Quantity))
            .ToList();

        var activeItems = items.Select(item => new ItemActivityViewModel
        {
            ItemName = item.ItemName,
            CurrentStock = item.CurrentStock,
            IncomingQuantity = movements.Where(x => x.ItemId == item.ItemId && x.TransactionType == TransactionType.Receipt).Sum(x => x.Quantity),
            OutgoingQuantity = movements.Where(x => x.ItemId == item.ItemId && x.TransactionType == TransactionType.Issue).Sum(x => x.Quantity)
        }).OrderByDescending(x => x.IncomingQuantity + x.OutgoingQuantity).Take(10).ToList();

        var model = new DashboardViewModel
        {
            TotalItems = items.Count,
            TotalStock = items.Sum(x => x.CurrentStock),
            TotalInventoryValue = items.Sum(x => x.CurrentStock) * 125,
            ReceivedToday = movements.Where(x => x.TransactionDate.Date == today && x.TransactionType == TransactionType.Receipt).Sum(x => x.Quantity),
            IssuedToday = movements.Where(x => x.TransactionDate.Date == today && x.TransactionType == TransactionType.Issue).Sum(x => x.Quantity),
            LowStockCount = items.Count(x => x.IsLowStock),
            RecentTransactions = await _transactions.GetRecentMovementsAsync(8),
            TopActiveItems = activeItems,
            LowStockItems = items.Where(x => x.IsLowStock).Take(5).ToList(),
            MonthlyReceiptSeries = JsonSerializer.Serialize(receiptSeries),
            MonthlyIssueSeries = JsonSerializer.Serialize(issueSeries)
        };

        return View(model);
    }
}
