using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WarehouseManagementSystem.Controllers;

[Authorize]
public class LocationsController : Controller
{
    public IActionResult Index() => View();
}
