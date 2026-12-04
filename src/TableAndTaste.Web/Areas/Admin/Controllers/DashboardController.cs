using Microsoft.AspNetCore.Mvc;
using TableAndTaste.Web.Models;

namespace TableAndTaste.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View(DemoDashboardData.Create());
    }
}
