namespace EBCaseStudy.Models;

public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
}
