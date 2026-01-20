using Microsoft.AspNetCore.Mvc;

namespace Bilet10.Areas.Admin.Controllers;

public class HomeController : Controller
{
    [Area("Admin")]
    public IActionResult Index()
    {
        return View();
    }
}
