using EBCaseStudy.Data;
using EBCaseStudy.Models;
using EBCaseStudy.Models.Api;
using Microsoft.EntityFrameworkCore;

namespace EBCaseStudy.Services;

public class OrderService(AppDbContext db, IProductApiService api) : IOrderService
{
    public async Task<Order> CreateOrderAsync(
        string submittedBy,
        IEnumerable<CreateOrderLineRequest> lines,
        CancellationToken cancellationToken = default)
    {
        var order = new Order { SubmittedBy = submittedBy, CreatedAt = DateTime.UtcNow };

        foreach (var line in lines)
        {
            var product = await api.GetProductAsync(line.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"Product {line.ProductId} not found.");

            var price = await api.GetLatestPriceAsync(line.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"No price found for product {line.ProductId}.");

            order.LineItems.Add(new OrderLineItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Sku = product.Sku,
                Category = product.Category,
                Quantity = line.Quantity,
                UnitPriceAtOrder = (decimal)price.Amount,
                UnitOfMeasure = price.UnitOfMeasure
            });
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task<Order?> GetOrderAsync(int id, CancellationToken cancellationToken = default)
        => await db.Orders.Include(o => o.LineItems).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<List<Order>> GetRecentOrdersAsync(int count = 20, CancellationToken cancellationToken = default)
        => await db.Orders
            .Include(o => o.LineItems)
            .OrderByDescending(o => o.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task<List<OrderLineItem>> GetOrderHistoryForProductAsync(int productId, CancellationToken cancellationToken = default)
        => await db.OrderLineItems
            .Include(li => li.Order)
            .Where(li => li.ProductId == productId)
            .OrderByDescending(li => li.Order.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<QuickBuyInfo?> GetQuickBuyInfoAsync(int productId, CancellationToken cancellationToken = default)
    {
        var lines = await db.OrderLineItems
            .Include(li => li.Order)
            .Where(li => li.ProductId == productId)
            .OrderBy(li => li.Order.CreatedAt)
            .ToListAsync(cancellationToken);

        if (lines.Count < 2)
            return null;

        double? confirmedQuantity = null;
        var previousQuantity = lines[0].Quantity;

        for (var i = 1; i < lines.Count; i++)
        {
            var currentQuantity = lines[i].Quantity;
            if (previousQuantity == currentQuantity)
                confirmedQuantity = currentQuantity;

            previousQuantity = currentQuantity;
        }

        if (!confirmedQuantity.HasValue)
            return null;

        var lastLine = lines[^1];
        return new QuickBuyInfo(confirmedQuantity.Value, lastLine.UnitOfMeasure, lastLine.UnitPriceAtOrder);
    }
}
