using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Services;
using WarehouseManagementSystem.ViewModels;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class StockTransferController : Controller
{
    private readonly WmsDbContext _db;
    private readonly IInventoryService _inventory;

    public StockTransferController(WmsDbContext db, IInventoryService inventory)
    {
        _db = db;
        _inventory = inventory;
    }

    public async Task<IActionResult> Index()
    {
        var transfers = await _db.StockMovements
            .Where(x => x.TransactionType == Models.TransactionType.Adjustment
                     && (x.Status == "Transfer-Out" || x.Status == "Transfer-In"))
            .Include(x => x.Item)
            .OrderByDescending(x => x.TransactionDate)
            .ToListAsync();

        var groups = transfers
            .GroupBy(x => x.TransactionNumber)
            .Select(g => new TransferGroupViewModel
            {
                TransferNumber = g.Key,
                TransferDate = g.First().TransactionDate,
                ItemName = g.First().Item?.ItemName ?? "-",
                ItemCode = g.First().Item?.ItemCode ?? "-",
                Quantity = g.First().Quantity,
                SourceLocation = g.FirstOrDefault(x => x.Status == "Transfer-Out")?.Location ?? "-",
                DestinationLocation = g.FirstOrDefault(x => x.Status == "Transfer-In")?.Location ?? "-"
            })
            .ToList();

        return View(groups);
    }

    public async Task<IActionResult> Create()
    {
        var model = new StockTransferViewModel();
        await PopulateItemsAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StockTransferViewModel model)
    {
        if (!ModelState.IsValid) { await PopulateItemsAsync(model); return View(model); }
        try
        {
            await _inventory.TransferAsync(model, CurrentUserId());
            TempData["Toast"] = "Stock transferred successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateItemsAsync(model);
            return View(model);
        }
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task PopulateItemsAsync(StockTransferViewModel model)
    {
        model.Items = await _db.Items.OrderBy(x => x.ItemName)
            .Select(x => new SelectListItem($"{x.ItemCode} - {x.ItemName}", x.ItemId.ToString())).ToListAsync();
    }
}
