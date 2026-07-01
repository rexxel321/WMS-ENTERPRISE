using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;
using WarehouseManagementSystem.ViewModels;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class PurchaseOrderController : Controller
{
    private readonly WmsDbContext _db;
    private readonly IPurchaseOrderRepository _repo;

    public PurchaseOrderController(WmsDbContext db, IPurchaseOrderRepository repo)
    {
        _db = db;
        _repo = repo;
    }

    public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var order = await _repo.GetByIdAsync(id);
        return order is null ? NotFound() : View(order);
    }

    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create()
    {
        var model = new PurchaseOrderViewModel();
        await PopulateSelectsAsync(model);
        return View(model);
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseOrderViewModel model)
    {
        var lines = model.Lines.Where(x => x.ItemId > 0 && x.Quantity > 0).ToList();
        if (lines.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Add at least one order item.");
        }

        if (!ModelState.IsValid) { await PopulateSelectsAsync(model); return View(model); }

        var order = new PurchaseOrder
        {
            OrderNumber = $"PO-{DateTime.UtcNow:yyyyMMddHHmmss}",
            OrderDate = model.OrderDate,
            ExpectedDate = model.ExpectedDate,
            SupplierId = model.SupplierId,
            UserId = CurrentUserId(),
            Notes = model.Notes,
            Status = PurchaseOrderStatus.Pending
        };

        foreach (var line in lines)
        {
            order.Details.Add(new PurchaseOrderDetail
            {
                ItemId = line.ItemId,
                Quantity = line.Quantity,
                ReceivedQuantity = 0
            });
        }

        await _repo.AddAsync(order);
        TempData["Toast"] = "Purchase order created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var order = await _repo.GetByIdAsync(id);
        if (order is null) return NotFound();
        if (order.Status != PurchaseOrderStatus.Pending) return BadRequest();

        order.Status = PurchaseOrderStatus.Approved;
        await _repo.UpdateAsync(order);
        TempData["Toast"] = "Purchase order approved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await _repo.GetByIdAsync(id);
        if (order is null) return NotFound();
        if (order.Status is PurchaseOrderStatus.Received or PurchaseOrderStatus.Cancelled) return BadRequest();

        order.Status = PurchaseOrderStatus.Cancelled;
        await _repo.UpdateAsync(order);
        TempData["Toast"] = "Purchase order cancelled.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Receive(int id)
    {
        var order = await _repo.GetByIdAsync(id);
        if (order is null) return NotFound();
        if (order.Status != PurchaseOrderStatus.Approved) return BadRequest();

        await using var transaction = await _db.Database.BeginTransactionAsync();

        order.Status = PurchaseOrderStatus.Received;

        foreach (var detail in order.Details)
        {
            var item = await _db.Items.FirstAsync(x => x.ItemId == detail.ItemId);
            var remaining = detail.Quantity - detail.ReceivedQuantity;
            if (remaining > 0)
            {
                item.CurrentStock += remaining;
                detail.ReceivedQuantity = detail.Quantity;

                _db.StockMovements.Add(new StockMovement
                {
                    ItemId = item.ItemId,
                    TransactionType = TransactionType.Receipt,
                    Quantity = remaining,
                    BalanceAfterTransaction = item.CurrentStock,
                    TransactionDate = DateTime.UtcNow,
                    TransactionNumber = order.OrderNumber,
                    Location = item.RackLocation
                });
            }
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Toast"] = "Purchase order received and stock updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task PopulateSelectsAsync(PurchaseOrderViewModel model)
    {
        model.Suppliers = await _db.Suppliers.OrderBy(x => x.SupplierName)
            .Select(x => new SelectListItem(x.SupplierName, x.SupplierId.ToString())).ToListAsync();
        model.Items = await _db.Items.OrderBy(x => x.ItemName)
            .Select(x => new SelectListItem($"{x.ItemCode} - {x.ItemName}", x.ItemId.ToString())).ToListAsync();
    }
}
