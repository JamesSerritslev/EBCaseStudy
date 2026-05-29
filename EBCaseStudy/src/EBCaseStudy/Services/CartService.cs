using System.Text.Json;
using EBCaseStudy.Models;
using EBCaseStudy.Models.Api;

namespace EBCaseStudy.Services;

public class CartService(IHttpContextAccessor httpContextAccessor)
{
    private const string CartSessionKey = "Cart";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public IReadOnlyList<CartItem> GetItems()
    {
        var session = httpContextAccessor.HttpContext?.Session;
        var json = session?.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json))
            return [];

        return JsonSerializer.Deserialize<List<CartItem>>(json, JsonOptions) ?? [];
    }

    public int ItemCount => GetItems().Count;

    public void AddItem(ProductDto product, PriceDto price, double quantity)
    {
        AddItem(product.Id, product.Name, product.Sku, quantity, price.UnitOfMeasure);
    }

    public void AddItem(int productId, string productName, string sku, double quantity, string unitOfMeasure)
    {
        var items = GetItems().ToList();
        var existing = items.FirstOrDefault(i => i.ProductId == productId);

        if (existing is not null)
        {
            existing.Quantity += quantity;
            existing.UnitOfMeasure = unitOfMeasure;
        }
        else
        {
            items.Add(new CartItem
            {
                ProductId = productId,
                ProductName = productName,
                Sku = sku,
                Quantity = quantity,
                UnitOfMeasure = unitOfMeasure
            });
        }

        SaveItems(items);
    }

    public void UpdateQuantity(int productId, double quantity)
    {
        var items = GetItems().ToList();
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            return;

        if (quantity <= 0)
            items.Remove(item);
        else
            item.Quantity = quantity;

        SaveItems(items);
    }

    public void RemoveItem(int productId)
    {
        var items = GetItems().Where(i => i.ProductId != productId).ToList();
        SaveItems(items);
    }

    public void Clear() => httpContextAccessor.HttpContext?.Session.Remove(CartSessionKey);

    private void SaveItems(List<CartItem> items)
    {
        var session = httpContextAccessor.HttpContext?.Session;
        session?.SetString(CartSessionKey, JsonSerializer.Serialize(items, JsonOptions));
    }
}
