using EBCaseStudy.Models.ViewModels;
using EBCaseStudy.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBCaseStudy.Controllers;

public class SettingsController(UserSessionService userSession) : Controller
{
    public IActionResult Index()
        => View(new SettingsViewModel { UserName = userSession.GetUserName() });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(SettingsViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.UserName))
        {
            ModelState.AddModelError(nameof(model.UserName), "Name is required.");
            return View(model);
        }

        userSession.SetUserName(model.UserName);
        TempData["Success"] = "Your name has been updated.";
        return RedirectToAction(nameof(Index));
    }
}
