using EBCaseStudy.Models.ViewModels;
using EBCaseStudy.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBCaseStudy.Controllers;

public class OrderSummaryController(
    CartService cart,
    IProductApiService api,
    IOrderService orderService,
    UserSessionService userSession) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var items = cart.GetItems();
        var lines = new List<OrderSummaryLineViewModel>();

        foreach (var item in items)
        {
            var price = await api.GetLatestPriceAsync(item.ProductId, cancellationToken);
            lines.Add(new OrderSummaryLineViewModel
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Sku = item.Sku,
                Quantity = item.Quantity,
                UnitOfMeasure = item.UnitOfMeasure,
                UnitPrice = price is null ? null : (decimal)price.Amount
            });
        }

        return View(new OrderSummaryViewModel { Lines = lines });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int productId, double quantity)
    {
        if (quantity <= 0)
            cart.RemoveItem(productId);
        else
            cart.UpdateQuantity(productId, quantity);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        cart.RemoveItem(productId);
        TempData["Success"] = "Item removed from order summary.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CancellationToken cancellationToken = default)
    {
        var items = cart.GetItems();
        if (items.Count == 0)
        {
            TempData["Error"] = "Your order summary is empty. Add products before placing an order.";
            return RedirectToAction(nameof(Index));
        }

        var order = await orderService.CreateOrderAsync(
            userSession.GetUserName(),
            items.Select(i => new CreateOrderLineRequest(i.ProductId, i.Quantity)),
            cancellationToken);

        cart.Clear();
        TempData["Success"] = $"Order #{order.Id} placed successfully.";
        return RedirectToAction("Details", "Orders", new { id = order.Id });
    }
}
