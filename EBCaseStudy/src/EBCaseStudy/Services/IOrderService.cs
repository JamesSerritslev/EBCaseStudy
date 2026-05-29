using EBCaseStudy.Models;
using EBCaseStudy.Models.Api;

namespace EBCaseStudy.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(string submittedBy, IEnumerable<CreateOrderLineRequest> lines, CancellationToken cancellationToken = default);
    Task<Order?> GetOrderAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Order>> GetRecentOrdersAsync(int count = 20, CancellationToken cancellationToken = default);
    Task<List<OrderLineItem>> GetOrderHistoryForProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<QuickBuyInfo?> GetQuickBuyInfoAsync(int productId, CancellationToken cancellationToken = default);
}

public record CreateOrderLineRequest(int ProductId, double Quantity);

public record QuickBuyInfo(double Quantity, string UnitOfMeasure, decimal LastPrice);
