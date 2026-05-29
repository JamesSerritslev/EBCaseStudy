namespace EBCaseStudy.Models.Api;

public class PriceDto
{
    public int Id { get; set; }
    public double Amount { get; set; }
    public DateTime DateTime { get; set; }
    public double Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public ProductDto? Product { get; set; }
}

public class PriceDtoPaginatedResponse
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
    public List<PriceDto> Items { get; set; } = [];
}
