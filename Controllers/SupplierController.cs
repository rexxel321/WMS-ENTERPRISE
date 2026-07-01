using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class SupplierController : Controller
{
    private readonly ISupplierRepository _suppliers;

    public SupplierController(ISupplierRepository suppliers) => _suppliers = suppliers;

    public async Task<IActionResult> Index() => View(await _suppliers.GetAllAsync());

    [Authorize(Roles = "Administrator")]
    public IActionResult Create() => View(new Supplier());

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Supplier supplier)
    {
        if (!ModelState.IsValid) return View(supplier);
        await _suppliers.AddAsync(supplier);
        TempData["Toast"] = "Supplier created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Edit(int id)
    {
        var supplier = await _suppliers.GetByIdAsync(id);
        return supplier is null ? NotFound() : View(supplier);
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Supplier supplier)
    {
        if (id != supplier.SupplierId) return BadRequest();
        if (!ModelState.IsValid) return View(supplier);
        await _suppliers.UpdateAsync(supplier);
        TempData["Toast"] = "Supplier updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var supplier = await _suppliers.GetByIdAsync(id);
        if (supplier is not null) await _suppliers.DeleteAsync(supplier);
        TempData["Toast"] = "Supplier deleted.";
        return RedirectToAction(nameof(Index));
    }
}
