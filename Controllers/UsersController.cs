using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;

namespace WarehouseManagementSystem.Controllers;

[Authorize(Roles = "Administrator")]
public class UsersController : Controller
{
    private readonly WmsDbContext _db;

    public UsersController(WmsDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Users.OrderBy(x => x.FullName).ToListAsync());
}
