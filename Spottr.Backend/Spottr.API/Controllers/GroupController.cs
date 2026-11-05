using Microsoft.AspNetCore.Mvc;

namespace Spottr.API.Controllers;

public class GroupController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}