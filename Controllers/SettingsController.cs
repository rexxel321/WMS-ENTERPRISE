using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WarehouseManagementSystem.Controllers;

[Authorize(Roles = "Administrator")]
public class SettingsController : Controller
{
    public IActionResult Index() => View();
}
