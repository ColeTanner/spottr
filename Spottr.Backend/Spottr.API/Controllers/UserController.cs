using Microsoft.AspNetCore.Mvc;

namespace Spottr.API.Controllers;

public class UserController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}