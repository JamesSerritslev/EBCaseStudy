using EBCaseStudy.Models.ViewModels;
using EBCaseStudy.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBCaseStudy.Controllers;

public class OrdersController(IOrderService orderService, CartService cart) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var orders = await orderService.GetRecentOrdersAsync(cancellationToken: cancellationToken);
        return View(orders);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var order = await orderService.GetOrderAsync(id, cancellationToken);
        if (order is null)
            return NotFound();

        return View(new OrderDetailViewModel
        {
            Id = order.Id,
            SubmittedBy = order.SubmittedBy,
            CreatedAt = order.CreatedAt,
            Status = order.Status.ToString(),
            LineItems = order.LineItems.Select(li => new OrderLineViewModel
            {
                ProductName = li.ProductName,
                Sku = li.Sku,
                Quantity = li.Quantity,
                UnitPriceAtOrder = li.UnitPriceAtOrder,
                UnitOfMeasure = li.UnitOfMeasure
            }).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReOrder(int id, CancellationToken cancellationToken = default)
    {
        var order = await orderService.GetOrderAsync(id, cancellationToken);
        if (order is null)
            return NotFound();

        foreach (var line in order.LineItems)
        {
            cart.AddItem(line.ProductId, line.ProductName, line.Sku, line.Quantity, line.UnitOfMeasure);
        }

        TempData["Success"] = $"Order #{order.Id} items added to your order summary.";
        TempData["SuccessUrl"] = Url.Action("Index", "OrderSummary");
        return RedirectToAction("Index", "OrderSummary");
    }
}
