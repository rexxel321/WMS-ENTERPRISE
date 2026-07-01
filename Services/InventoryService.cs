using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.ViewModels;

namespace WarehouseManagementSystem.Services;

public class InventoryService : IInventoryService
{
    private readonly WmsDbContext _db;

    public InventoryService(WmsDbContext db) => _db = db;

    public async Task CreateReceiptAsync(GoodsReceiptViewModel model, int userId)
    {
        var lines = model.Lines.Where(x => x.ItemId > 0 && x.Quantity > 0).ToList();
        if (lines.Count == 0) throw new InvalidOperationException("Add at least one receipt item.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var receipt = new GoodsReceipt
        {
            ReceiptNumber = $"GR-{DateTime.UtcNow:yyyyMMddHHmmss}",
            ReceiptDate = model.ReceiptDate,
            SupplierId = model.SupplierId,
            UserId = userId
        };

        foreach (var line in lines)
        {
            var item = await _db.Items.FirstAsync(x => x.ItemId == line.ItemId);
            item.CurrentStock += line.Quantity;
            receipt.Details.Add(new GoodsReceiptDetail { ItemId = item.ItemId, Quantity = line.Quantity });
            _db.StockMovements.Add(new StockMovement
            {
                ItemId = item.ItemId,
                TransactionType = TransactionType.Receipt,
                Quantity = line.Quantity,
                BalanceAfterTransaction = item.CurrentStock,
                TransactionDate = model.ReceiptDate,
                TransactionNumber = receipt.ReceiptNumber,
                Location = item.RackLocation
            });
        }

        _db.GoodsReceipts.Add(receipt);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task CreateIssueAsync(GoodsIssueViewModel model, int userId)
    {
        var lines = model.Lines.Where(x => x.ItemId > 0 && x.Quantity > 0).ToList();
        if (lines.Count == 0) throw new InvalidOperationException("Add at least one issue item.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var issue = new GoodsIssue
        {
            IssueNumber = $"GI-{DateTime.UtcNow:yyyyMMddHHmmss}",
            IssueDate = model.IssueDate,
            Department = model.Department,
            UserId = userId
        };

        foreach (var line in lines)
        {
            var item = await _db.Items.FirstAsync(x => x.ItemId == line.ItemId);
            if (item.CurrentStock < line.Quantity)
            {
                throw new InvalidOperationException($"{item.ItemName} only has {item.CurrentStock:n2} {item.Unit} available.");
            }

            item.CurrentStock -= line.Quantity;
            issue.Details.Add(new GoodsIssueDetail { ItemId = item.ItemId, Quantity = line.Quantity });
            _db.StockMovements.Add(new StockMovement
            {
                ItemId = item.ItemId,
                TransactionType = TransactionType.Issue,
                Quantity = line.Quantity,
                BalanceAfterTransaction = item.CurrentStock,
                TransactionDate = model.IssueDate,
                TransactionNumber = issue.IssueNumber,
                Location = item.RackLocation
            });
        }

        _db.GoodsIssues.Add(issue);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task TransferAsync(StockTransferViewModel model, int userId)
    {
        if (string.Equals(model.SourceLocation, model.DestinationLocation, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Source and destination locations must be different.");

        var item = await _db.Items.FirstOrDefaultAsync(x => x.ItemId == model.ItemId)
            ?? throw new InvalidOperationException("Item not found.");

        await using var dbTransaction = await _db.Database.BeginTransactionAsync();

        var transferNumber = $"TRF-{DateTime.UtcNow:yyyyMMddHHmmss}";

        _db.StockMovements.Add(new StockMovement
        {
            ItemId = item.ItemId,
            TransactionType = TransactionType.Adjustment,
            Quantity = model.Quantity,
            BalanceAfterTransaction = item.CurrentStock,
            TransactionDate = model.TransferDate,
            TransactionNumber = transferNumber,
            Location = model.SourceLocation,
            Status = "Transfer-Out"
        });

        _db.StockMovements.Add(new StockMovement
        {
            ItemId = item.ItemId,
            TransactionType = TransactionType.Adjustment,
            Quantity = model.Quantity,
            BalanceAfterTransaction = item.CurrentStock,
            TransactionDate = model.TransferDate,
            TransactionNumber = transferNumber,
            Location = model.DestinationLocation,
            Status = "Transfer-In"
        });

        await _db.SaveChangesAsync();
        await dbTransaction.CommitAsync();
    }
}
