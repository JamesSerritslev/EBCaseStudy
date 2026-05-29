using EBCaseStudy.Models.Api;

namespace EBCaseStudy.Services;

public interface IProductApiService
{
    Task<ProductDtoPaginatedResponse> GetProductsAsync(
        int pageNumber = 1,
        int pageSize = 24,
        string? category = null,
        string? name = null,
        string? sortBy = "Name",
        string? sortDirection = "asc",
        CancellationToken cancellationToken = default);

    Task<ProductDto?> GetProductAsync(int id, CancellationToken cancellationToken = default);
    Task<List<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<PriceDto?> GetLatestPriceAsync(int productId, CancellationToken cancellationToken = default);
    Task<List<PriceDto>> GetPriceHistoryAsync(int productId, DateTime? startDate = null, CancellationToken cancellationToken = default);
}
