using EBCaseStudy.Models.ViewModels;
using EBCaseStudy.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBCaseStudy.Controllers;

public class HomeController(
    IProductApiService api,
    IOrderService orderService) : Controller
{
    public async Task<IActionResult> Index(string? category, string? name, int page = 1, CancellationToken cancellationToken = default)
    {
        var products = await api.GetProductsAsync(pageNumber: page, pageSize: 24, category: category, name: name, cancellationToken: cancellationToken);
        var categories = await api.GetCategoriesAsync(cancellationToken);

        var quickBuy = new Dictionary<int, QuickBuyCardInfo>();
        var latestPrices = new Dictionary<int, decimal?>();

        var enrichTasks = products.Items.Select(async product =>
        {
            var info = await orderService.GetQuickBuyInfoAsync(product.Id, cancellationToken);
            var price = await api.GetLatestPriceAsync(product.Id, cancellationToken);
            return (product.Id, info, price);
        });

        foreach (var result in await Task.WhenAll(enrichTasks))
        {
            if (result.info is not null)
                quickBuy[result.Id] = new QuickBuyCardInfo(result.info.Quantity, result.info.UnitOfMeasure);

            latestPrices[result.Id] = result.price is null ? null : (decimal)result.price.Amount;
        }

        return View(new HomeIndexViewModel
        {
            Products = products,
            Categories = categories,
            SelectedCategory = category,
            SearchName = name,
            QuickBuyByProduct = quickBuy,
            LatestPrices = latestPrices
        });
    }
}
