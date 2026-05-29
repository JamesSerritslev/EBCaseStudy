namespace EBCaseStudy.Models;

public class Order
{
    public int Id { get; set; }
    public string SubmittedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public List<OrderLineItem> LineItems { get; set; } = [];
}

public enum OrderStatus
{
    Pending,
    Approved,
    Rejected
}

public class OrderLineItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public decimal UnitPriceAtOrder { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
}
