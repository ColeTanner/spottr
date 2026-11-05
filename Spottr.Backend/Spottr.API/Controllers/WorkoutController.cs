using Microsoft.AspNetCore.Mvc;

namespace Spottr.API.Controllers;

public class WorkoutController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}