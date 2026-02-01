using Microsoft.AspNetCore.Mvc;

namespace SizzlingHotProductsMVC.Controllers;

public class SizzlingHotController : Controller
{  
    public IActionResult Index()
    {
        var service = new SizzlingHotService();
        var results = service.GetResults();
        return View(results);
    }
}
