using Microsoft.AspNetCore.Mvc;

namespace EBCaseStudy.Controllers;

public class AnalyticsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
