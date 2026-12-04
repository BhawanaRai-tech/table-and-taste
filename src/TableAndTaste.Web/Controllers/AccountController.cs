using Microsoft.AspNetCore.Mvc;

namespace TableAndTaste.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }
}
