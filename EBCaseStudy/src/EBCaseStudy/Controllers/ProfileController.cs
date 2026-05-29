using EBCaseStudy.Models.ViewModels;
using EBCaseStudy.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBCaseStudy.Controllers;

public class ProfileController(UserSessionService userSession, IOrderService orderService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        ViewBag.RecentOrders = await orderService.GetRecentOrdersAsync(count: 10, cancellationToken: cancellationToken);
        return View(new ProfileViewModel { UserName = userSession.GetUserName() });
    }
}
