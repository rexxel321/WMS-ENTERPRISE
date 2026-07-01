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
public class GoodsIssueController : Controller
{
    private readonly WmsDbContext _db;
    private readonly IInventoryService _inventory;

    public GoodsIssueController(WmsDbContext db, IInventoryService inventory)
    {
        _db = db;
        _inventory = inventory;
    }

    public async Task<IActionResult> Index()
    {
        var issues = await _db.GoodsIssues.Include(x => x.Details)
            .OrderByDescending(x => x.IssueDate).ToListAsync();
        return View(issues);
    }

    public async Task<IActionResult> Create() => View(await BuildModelAsync(new GoodsIssueViewModel()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoodsIssueViewModel model)
    {
        if (!ModelState.IsValid) return View(await BuildModelAsync(model));
        try
        {
            await _inventory.CreateIssueAsync(model, CurrentUserId());
            TempData["Toast"] = "Goods issue posted and stock updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await BuildModelAsync(model));
        }
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<GoodsIssueViewModel> BuildModelAsync(GoodsIssueViewModel model)
    {
        model.Items = await _db.Items.OrderBy(x => x.ItemName)
            .Select(x => new SelectListItem($"{x.ItemCode} - {x.ItemName} ({x.CurrentStock:n0} {x.Unit})", x.ItemId.ToString())).ToListAsync();
        return model;
    }
}
