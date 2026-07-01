using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Services;

namespace WarehouseManagementSystem.Data;

public static class WmsSeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<WmsDbContext>();
        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User { FullName = "System Administrator", Email = "admin@wms.local", PasswordHash = PasswordHasher.Hash("Admin@123"), Role = UserRole.Administrator },
                new User { FullName = "Warehouse Staff", Email = "staff@wms.local", PasswordHash = PasswordHasher.Hash("Staff@123"), Role = UserRole.WarehouseStaff });
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Automation", Description = "Automation and control components" },
                new Category { Name = "Electrical", Description = "Electrical parts and breakers" },
                new Category { Name = "Sensors", Description = "Sensing and measurement devices" },
                new Category { Name = "Mechanical", Description = "Mechanical and hydraulic components" },
                new Category { Name = "Consumables", Description = "Consumable supplies and packaging" },
                new Category { Name = "Safety", Description = "Safety equipment and PPE" },
                new Category { Name = "Tools", Description = "Hand tools and workshop equipment" });
            await db.SaveChangesAsync();
        }

        if (!await db.Suppliers.AnyAsync())
        {
            db.Suppliers.AddRange(
                new Supplier { SupplierName = "Schneider Industrial Supply", Address = "Industrial Estate A", PhoneNumber = "+66 02 111 2000", Email = "orders@schneider-supply.test" },
                new Supplier { SupplierName = "Toyota Logistics Parts", Address = "Warehouse Zone B", PhoneNumber = "+66 02 222 3000", Email = "parts@toyota-logistics.test" },
                new Supplier { SupplierName = "Omron Component Hub", Address = "Technology Park", PhoneNumber = "+66 02 333 4000", Email = "hub@omron-components.test" },
                new Supplier { SupplierName = "Safety Gear Ltd.", Address = "Safety Zone C", PhoneNumber = "+66 02 444 5000", Email = "orders@safetygear.test" },
                new Supplier { SupplierName = "Tool Masters Co.", Address = "Tool District D", PhoneNumber = "+66 02 555 6000", Email = "sales@toolmasters.test" });
            await db.SaveChangesAsync();
        }

        if (!await db.Items.AnyAsync())
        {
            var autoCat = await db.Categories.FirstAsync(x => x.Name == "Automation");
            var elecCat = await db.Categories.FirstAsync(x => x.Name == "Electrical");
            var sensCat = await db.Categories.FirstAsync(x => x.Name == "Sensors");
            var mechCat = await db.Categories.FirstAsync(x => x.Name == "Mechanical");
            var consCat = await db.Categories.FirstAsync(x => x.Name == "Consumables");
            var safeCat = await db.Categories.FirstAsync(x => x.Name == "Safety");
            var toolCat = await db.Categories.FirstAsync(x => x.Name == "Tools");

            db.Items.AddRange(
                new Item { ItemCode = "WMS-AX-1001", ItemName = "Servo Motor Assembly", CategoryId = autoCat.CategoryId, Unit = "pcs", CurrentStock = 120, MinimumStock = 25, RackLocation = "A1-01" },
                new Item { ItemCode = "WMS-CB-2204", ItemName = "Control Breaker 20A", CategoryId = elecCat.CategoryId, Unit = "pcs", CurrentStock = 38, MinimumStock = 40, RackLocation = "B2-12" },
                new Item { ItemCode = "WMS-SN-7802", ItemName = "Proximity Sensor", CategoryId = sensCat.CategoryId, Unit = "pcs", CurrentStock = 215, MinimumStock = 50, RackLocation = "C3-08" },
                new Item { ItemCode = "WMS-HY-3320", ItemName = "Hydraulic Valve Kit", CategoryId = mechCat.CategoryId, Unit = "set", CurrentStock = 18, MinimumStock = 20, RackLocation = "D1-04" },
                new Item { ItemCode = "WMS-PK-0901", ItemName = "Protective Packaging", CategoryId = consCat.CategoryId, Unit = "roll", CurrentStock = 460, MinimumStock = 80, RackLocation = "E4-20" },
                new Item { ItemCode = "WMS-PL-4501", ItemName = "PLC Module X200", CategoryId = autoCat.CategoryId, Unit = "pcs", CurrentStock = 45, MinimumStock = 10, RackLocation = "A2-05" },
                new Item { ItemCode = "WMS-CB-5602", ItemName = "Circuit Breaker 40A", CategoryId = elecCat.CategoryId, Unit = "pcs", CurrentStock = 25, MinimumStock = 15, RackLocation = "B1-08" },
                new Item { ItemCode = "WMS-TP-3301", ItemName = "Temperature Probe PT100", CategoryId = sensCat.CategoryId, Unit = "pcs", CurrentStock = 80, MinimumStock = 20, RackLocation = "C1-03" },
                new Item { ItemCode = "WMS-BR-2101", ItemName = "Bearing Set SKF 6205", CategoryId = mechCat.CategoryId, Unit = "set", CurrentStock = 60, MinimumStock = 30, RackLocation = "D2-10" },
                new Item { ItemCode = "WMS-LB-1001", ItemName = "Label Rolls 4x6", CategoryId = consCat.CategoryId, Unit = "roll", CurrentStock = 30, MinimumStock = 50, RackLocation = "E3-07" },
                new Item { ItemCode = "WMS-SF-6601", ItemName = "Safety Helmet Pro", CategoryId = safeCat.CategoryId, Unit = "pcs", CurrentStock = 100, MinimumStock = 20, RackLocation = "F1-02" },
                new Item { ItemCode = "WMS-TK-8802", ItemName = "Torque Wrench Set", CategoryId = toolCat.CategoryId, Unit = "set", CurrentStock = 15, MinimumStock = 5, RackLocation = "G1-06" });
            await db.SaveChangesAsync();
        }

        var admin = await db.Users.FirstAsync(x => x.Email == "admin@wms.local");
        var staff = await db.Users.FirstAsync(x => x.Email == "staff@wms.local");
        var schneider = await db.Suppliers.FirstAsync(x => x.Email == "orders@schneider-supply.test");
        var toyota = await db.Suppliers.FirstAsync(x => x.Email == "parts@toyota-logistics.test");
        var omron = await db.Suppliers.FirstAsync(x => x.Email == "hub@omron-components.test");

        var servoMotor = await db.Items.FirstAsync(x => x.ItemCode == "WMS-AX-1001");
        var controlBreaker = await db.Items.FirstAsync(x => x.ItemCode == "WMS-CB-2204");
        var proxSensor = await db.Items.FirstAsync(x => x.ItemCode == "WMS-SN-7802");
        var hydraulicValve = await db.Items.FirstAsync(x => x.ItemCode == "WMS-HY-3320");
        var packaging = await db.Items.FirstAsync(x => x.ItemCode == "WMS-PK-0901");
        var plcModule = await db.Items.FirstAsync(x => x.ItemCode == "WMS-PL-4501");
        var tempProbe = await db.Items.FirstAsync(x => x.ItemCode == "WMS-TP-3301");

        if (!await db.PurchaseOrders.AnyAsync())
        {
            var po1 = new PurchaseOrder
            {
                OrderNumber = "PO-20250115001",
                OrderDate = new DateTime(2026, 6, 10),
                ExpectedDate = new DateTime(2026, 6, 25),
                SupplierId = schneider.SupplierId,
                UserId = admin.UserId,
                Status = PurchaseOrderStatus.Approved,
                Notes = "Routine restock for automation components"
            };
            po1.Details.Add(new PurchaseOrderDetail { ItemId = servoMotor.ItemId, Quantity = 30, ReceivedQuantity = 0 });
            po1.Details.Add(new PurchaseOrderDetail { ItemId = controlBreaker.ItemId, Quantity = 50, ReceivedQuantity = 0 });
            po1.Details.Add(new PurchaseOrderDetail { ItemId = plcModule.ItemId, Quantity = 10, ReceivedQuantity = 0 });

            var po2 = new PurchaseOrder
            {
                OrderNumber = "PO-20250115002",
                OrderDate = new DateTime(2026, 6, 14),
                ExpectedDate = new DateTime(2026, 7, 5),
                SupplierId = omron.SupplierId,
                UserId = staff.UserId,
                Status = PurchaseOrderStatus.Pending,
                Notes = "Sensor and probe replacement order"
            };
            po2.Details.Add(new PurchaseOrderDetail { ItemId = proxSensor.ItemId, Quantity = 100, ReceivedQuantity = 0 });
            po2.Details.Add(new PurchaseOrderDetail { ItemId = tempProbe.ItemId, Quantity = 40, ReceivedQuantity = 0 });

            db.PurchaseOrders.AddRange(po1, po2);
            await db.SaveChangesAsync();
        }

        if (!await db.GoodsReceipts.AnyAsync())
        {
            var gr = new GoodsReceipt
            {
                ReceiptNumber = "GR-20260101001",
                ReceiptDate = new DateTime(2026, 6, 12),
                SupplierId = toyota.SupplierId,
                UserId = staff.UserId
            };
            gr.Details.Add(new GoodsReceiptDetail { ItemId = controlBreaker.ItemId, Quantity = 20 });
            gr.Details.Add(new GoodsReceiptDetail { ItemId = hydraulicValve.ItemId, Quantity = 10 });

            controlBreaker.CurrentStock += 20;
            hydraulicValve.CurrentStock += 10;

            db.GoodsReceipts.Add(gr);
            db.StockMovements.Add(new StockMovement
            {
                ItemId = controlBreaker.ItemId, TransactionType = TransactionType.Receipt, Quantity = 20,
                BalanceAfterTransaction = controlBreaker.CurrentStock, TransactionDate = gr.ReceiptDate,
                TransactionNumber = gr.ReceiptNumber, Location = controlBreaker.RackLocation, Status = "Completed"
            });
            db.StockMovements.Add(new StockMovement
            {
                ItemId = hydraulicValve.ItemId, TransactionType = TransactionType.Receipt, Quantity = 10,
                BalanceAfterTransaction = hydraulicValve.CurrentStock, TransactionDate = gr.ReceiptDate,
                TransactionNumber = gr.ReceiptNumber, Location = hydraulicValve.RackLocation, Status = "Completed"
            });

            await db.SaveChangesAsync();
        }

        if (!await db.GoodsIssues.AnyAsync())
        {
            var gi = new GoodsIssue
            {
                IssueNumber = "GI-20260101001",
                IssueDate = new DateTime(2026, 6, 13),
                Department = "Production Line A",
                UserId = staff.UserId
            };
            gi.Details.Add(new GoodsIssueDetail { ItemId = servoMotor.ItemId, Quantity = 5 });
            gi.Details.Add(new GoodsIssueDetail { ItemId = proxSensor.ItemId, Quantity = 20 });

            servoMotor.CurrentStock -= 5;
            proxSensor.CurrentStock -= 20;

            db.GoodsIssues.Add(gi);
            db.StockMovements.Add(new StockMovement
            {
                ItemId = servoMotor.ItemId, TransactionType = TransactionType.Issue, Quantity = 5,
                BalanceAfterTransaction = servoMotor.CurrentStock, TransactionDate = gi.IssueDate,
                TransactionNumber = gi.IssueNumber, Location = servoMotor.RackLocation, Status = "Completed"
            });
            db.StockMovements.Add(new StockMovement
            {
                ItemId = proxSensor.ItemId, TransactionType = TransactionType.Issue, Quantity = 20,
                BalanceAfterTransaction = proxSensor.CurrentStock, TransactionDate = gi.IssueDate,
                TransactionNumber = gi.IssueNumber, Location = proxSensor.RackLocation, Status = "Completed"
            });

            await db.SaveChangesAsync();
        }

        if (!await db.StockMovements.AnyAsync(x => x.TransactionType == TransactionType.Adjustment && x.Status == "Transfer-Out"))
        {
            var trfNumber = "TRF-20260101001";

            db.StockMovements.Add(new StockMovement
            {
                ItemId = packaging.ItemId, TransactionType = TransactionType.Adjustment, Quantity = 50,
                BalanceAfterTransaction = packaging.CurrentStock, TransactionDate = new DateTime(2026, 6, 11),
                TransactionNumber = trfNumber, Location = packaging.RackLocation, Status = "Transfer-Out"
            });
            db.StockMovements.Add(new StockMovement
            {
                ItemId = packaging.ItemId, TransactionType = TransactionType.Adjustment, Quantity = 50,
                BalanceAfterTransaction = packaging.CurrentStock, TransactionDate = new DateTime(2026, 6, 11),
                TransactionNumber = trfNumber, Location = "E4-15", Status = "Transfer-In"
            });

            await db.SaveChangesAsync();
        }
    }
}
