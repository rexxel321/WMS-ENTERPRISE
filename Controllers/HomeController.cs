using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WarehouseManagementSystem.Controllers;

public class HomeController : Controller
{
    [AllowAnonymous]
    public IActionResult Error() => View();
}
