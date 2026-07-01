using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class ItemController : Controller
{
    private readonly IItemRepository _items;
    private readonly WmsDbContext _db;

    public ItemController(IItemRepository items, WmsDbContext db)
    {
        _items = items;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _db.Items.Include(x => x.Category).OrderBy(x => x.ItemName).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.Items.Include(x => x.Category).FirstOrDefaultAsync(x => x.ItemId == id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await GetCategorySelectListAsync();
        return View(new Item());
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Item item)
    {
        if (await _items.CodeExistsAsync(item.ItemCode)) ModelState.AddModelError(nameof(Item.ItemCode), "Item code must be unique.");
        if (!ModelState.IsValid) { ViewBag.Categories = await GetCategorySelectListAsync(); return View(item); }
        await _items.AddAsync(item);
        TempData["Toast"] = "Item created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _items.GetByIdAsync(id);
        if (item is null) return NotFound();
        ViewBag.Categories = await GetCategorySelectListAsync();
        return View(item);
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Item item)
    {
        if (id != item.ItemId) return BadRequest();
        if (await _items.CodeExistsAsync(item.ItemCode, item.ItemId)) ModelState.AddModelError(nameof(Item.ItemCode), "Item code must be unique.");
        if (!ModelState.IsValid) { ViewBag.Categories = await GetCategorySelectListAsync(); return View(item); }
        await _items.UpdateAsync(item);
        TempData["Toast"] = "Item updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _items.GetByIdAsync(id);
        if (item is not null) await _items.DeleteAsync(item);
        TempData["Toast"] = "Item deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<SelectListItem>> GetCategorySelectListAsync() =>
        await _db.Categories.OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.CategoryId.ToString())).ToListAsync();
}
