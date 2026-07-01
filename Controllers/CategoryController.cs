using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;

namespace WarehouseManagementSystem.Controllers;

[Authorize(Roles = "Administrator")]
public class CategoryController : Controller
{
    private readonly ICategoryRepository _categories;

    public CategoryController(ICategoryRepository categories) => _categories = categories;

    public async Task<IActionResult> Index() => View(await _categories.GetAllAsync());

    public IActionResult Create() => View(new Category());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (await _categories.NameExistsAsync(category.Name)) ModelState.AddModelError(nameof(Category.Name), "Category name must be unique.");
        if (!ModelState.IsValid) return View(category);
        await _categories.AddAsync(category);
        TempData["Toast"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.CategoryId) return BadRequest();
        if (await _categories.NameExistsAsync(category.Name, category.CategoryId)) ModelState.AddModelError(nameof(Category.Name), "Category name must be unique.");
        if (!ModelState.IsValid) return View(category);
        await _categories.UpdateAsync(category);
        TempData["Toast"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is not null) await _categories.DeleteAsync(category);
        TempData["Toast"] = "Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}
