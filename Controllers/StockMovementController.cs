using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Repositories;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class StockMovementController : Controller
{
    private readonly ITransactionRepository _transactions;

    public StockMovementController(ITransactionRepository transactions) => _transactions = transactions;

    public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
    {
        var from = fromDate ?? DateTime.Today.AddMonths(-1);
        var to = toDate ?? DateTime.Today;
        ViewBag.FromDate = from.ToString("yyyy-MM-dd");
        ViewBag.ToDate = to.ToString("yyyy-MM-dd");
        return View(await _transactions.GetMovementsAsync(from, to));
    }
}
