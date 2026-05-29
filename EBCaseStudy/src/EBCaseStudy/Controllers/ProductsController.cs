using EBCaseStudy.Models.ViewModels;
using EBCaseStudy.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBCaseStudy.Controllers;

public class ProductsController(
    IProductApiService api,
    IOrderService orderService,
    CartService cart) : Controller
{
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var product = await api.GetProductAsync(id, cancellationToken);
        if (product is null)
            return NotFound();

        var latestPrice = await api.GetLatestPriceAsync(id, cancellationToken);
        var priceHistory = await api.GetPriceHistoryAsync(id, cancellationToken: cancellationToken);
        var orderLines = await orderService.GetOrderHistoryForProductAsync(id, cancellationToken);

        var quickBuy = await orderService.GetQuickBuyInfoAsync(id, cancellationToken);

        return View(new ProductDetailViewModel
        {
            Product = product,
            LatestPrice = latestPrice,
            PriceHistory = priceHistory,
            OrderHistory = orderLines.Select(li => new OrderHistoryPoint(
                li.Order.CreatedAt,
                li.Quantity,
                li.UnitPriceAtOrder)).ToList(),
            DefaultQuantity = quickBuy?.Quantity ?? 1
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToOrder(CreateOrderViewModel model, CancellationToken cancellationToken = default)
    {
        if (model.Quantity <= 0)
        {
            TempData["Error"] = "Quantity must be greater than zero.";
            return RedirectToAction(nameof(Details), new { id = model.ProductId });
        }

        var product = await api.GetProductAsync(model.ProductId, cancellationToken);
        if (product is null)
            return NotFound();

        var price = await api.GetLatestPriceAsync(model.ProductId, cancellationToken);
        if (price is null)
        {
            TempData["Error"] = "No price available for this product.";
            return RedirectToAction(nameof(Details), new { id = model.ProductId });
        }

        cart.AddItem(product, price, model.Quantity);
        TempData["Success"] = $"Added {model.Quantity} {price.UnitOfMeasure} of {product.Name} to your order summary.";
        TempData["SuccessUrl"] = Url.Action("Index", "OrderSummary");
        return RedirectToAction(nameof(Details), new { id = model.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickBuy(int productId, string? returnUrl, CancellationToken cancellationToken = default)
    {
        var quickBuy = await orderService.GetQuickBuyInfoAsync(productId, cancellationToken);
        if (quickBuy is null)
        {
            TempData["Error"] = "No previous order found for this product. Open the product page to place your first order.";
            return RedirectToAction(nameof(Details), new { id = productId });
        }

        var product = await api.GetProductAsync(productId, cancellationToken);
        if (product is null)
            return NotFound();

        var price = await api.GetLatestPriceAsync(productId, cancellationToken);
        if (price is null)
        {
            TempData["Error"] = "No price available for this product.";
            return RedirectToAction(nameof(Details), new { id = productId });
        }

        cart.AddItem(product, price, quickBuy.Quantity);
        TempData["Success"] = $"Added {quickBuy.Quantity} {quickBuy.UnitOfMeasure} of {product.Name} to your order summary.";
        TempData["SuccessUrl"] = Url.Action("Index", "OrderSummary");
        return RedirectToLocal(returnUrl, RedirectToAction("Index", "Home"));
    }

    private IActionResult RedirectToLocal(string? returnUrl, IActionResult fallback)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return fallback;
    }
}
