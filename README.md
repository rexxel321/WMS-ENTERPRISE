# Warehouse Management System

ASP.NET Core MVC warehouse management application with SQL Server, Entity Framework Core, role-based cookie authentication, inventory transactions, dashboard analytics, DataTables, Chart.js, ClosedXML Excel export, and QuestPDF PDF export.

## Demo Users

| Role | Email | Password |
| --- | --- | --- |
| Administrator | `admin@wms.local` | `Admin@123` |
| Warehouse Staff | `staff@wms.local` | `Staff@123` |

## Run Locally

1. Install the .NET 8 SDK and SQL Server LocalDB or update `appsettings.json` with your SQL Server connection string.
2. Restore packages:
   ```powershell
   dotnet restore
   ```
3. Run the application:
   ```powershell
   dotnet run
   ```
4. Open the URL printed by ASP.NET Core and sign in with one of the demo users.

The app uses EF Core Code First and calls `Database.EnsureCreatedAsync()` on startup for quick local setup. For production, replace that with migrations:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Included Modules

- Authentication and role-based authorization
- Dashboard KPIs, recent transactions, low stock alerts, and Chart.js analytics
- Item and supplier CRUD
- Goods receipt with automatic stock increase
- Goods issue with negative stock prevention
- Stock movement history with running balance
- Reports with Excel and PDF export
- Responsive Bootstrap 5 corporate dashboard layout
