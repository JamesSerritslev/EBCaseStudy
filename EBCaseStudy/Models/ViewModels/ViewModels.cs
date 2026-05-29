using EBCaseStudy.Models.Api;

namespace EBCaseStudy.Models.ViewModels;

public class HomeIndexViewModel
{
    public ProductDtoPaginatedResponse Products { get; set; } = new();
    public List<string> Categories { get; set; } = [];
    public string? SelectedCategory { get; set; }
    public string? SearchName { get; set; }
    public Dictionary<int, QuickBuyCardInfo> QuickBuyByProduct { get; set; } = [];
    public Dictionary<int, decimal?> LatestPrices { get; set; } = [];
}

public record QuickBuyCardInfo(double Quantity, string UnitOfMeasure);

public class ProductDetailViewModel
{
    public ProductDto Product { get; set; } = null!;
    public PriceDto? LatestPrice { get; set; }
    public List<PriceDto> PriceHistory { get; set; } = [];
    public List<OrderHistoryPoint> OrderHistory { get; set; } = [];
    public double DefaultQuantity { get; set; } = 1;
}

public record OrderHistoryPoint(DateTime Date, double Quantity, decimal UnitPrice);

public class CreateOrderViewModel
{
    public int ProductId { get; set; }
    public double Quantity { get; set; } = 1;
}

public class OrderDetailViewModel
{
    public int Id { get; set; }
    public string SubmittedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<OrderLineViewModel> LineItems { get; set; } = [];
    public decimal Total => LineItems.Sum(li => li.LineTotal);
}

public class OrderLineViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public decimal UnitPriceAtOrder { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
    public decimal LineTotal => UnitPriceAtOrder * (decimal)Quantity;
}

public class ProfileViewModel
{
    public string UserName { get; set; } = string.Empty;
}

public class SettingsViewModel
{
    public string UserName { get; set; } = string.Empty;
}

public class OrderSummaryViewModel
{
    public List<OrderSummaryLineViewModel> Lines { get; set; } = [];
    public decimal EstimatedTotal => Lines.Sum(l => l.LineTotal ?? 0);
    public bool HasItems => Lines.Count > 0;
}

public class OrderSummaryLineViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
    public decimal? UnitPrice { get; set; }
    public decimal? LineTotal => UnitPrice.HasValue ? UnitPrice.Value * (decimal)Quantity : null;
}
