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
public class GoodsReceiptController : Controller
{
    private readonly WmsDbContext _db;
    private readonly IInventoryService _inventory;

    public GoodsReceiptController(WmsDbContext db, IInventoryService inventory)
    {
        _db = db;
        _inventory = inventory;
    }

    public async Task<IActionResult> Index()
    {
        var receipts = await _db.GoodsReceipts.Include(x => x.Supplier).Include(x => x.Details)
            .OrderByDescending(x => x.ReceiptDate).ToListAsync();
        return View(receipts);
    }

    public async Task<IActionResult> Create() => View(await BuildModelAsync(new GoodsReceiptViewModel()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoodsReceiptViewModel model)
    {
        if (!ModelState.IsValid) return View(await BuildModelAsync(model));
        try
        {
            await _inventory.CreateReceiptAsync(model, CurrentUserId());
            TempData["Toast"] = "Goods receipt posted and stock updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await BuildModelAsync(model));
        }
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<GoodsReceiptViewModel> BuildModelAsync(GoodsReceiptViewModel model)
    {
        model.Suppliers = await _db.Suppliers.OrderBy(x => x.SupplierName)
            .Select(x => new SelectListItem(x.SupplierName, x.SupplierId.ToString())).ToListAsync();
        model.Items = await _db.Items.OrderBy(x => x.ItemName)
            .Select(x => new SelectListItem($"{x.ItemCode} - {x.ItemName}", x.ItemId.ToString())).ToListAsync();
        return model;
    }
}
