using System.Text.Json;
using EBCaseStudy.Models.Api;

namespace EBCaseStudy.Services;

public class ProductApiService(HttpClient httpClient) : IProductApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ProductDtoPaginatedResponse> GetProductsAsync(
        int pageNumber = 1,
        int pageSize = 24,
        string? category = null,
        string? name = null,
        string? sortBy = "Name",
        string? sortDirection = "asc",
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"PageNumber={pageNumber}",
            $"PageSize={pageSize}",
            $"sortBy={sortBy}",
            $"sortDirection={sortDirection}"
        };

        if (!string.IsNullOrWhiteSpace(category))
            query.Add($"category={Uri.EscapeDataString(category)}");
        if (!string.IsNullOrWhiteSpace(name))
            query.Add($"name={Uri.EscapeDataString(name)}");

        var url = $"/api/products?{string.Join("&", query)}";
        return await GetAsync<ProductDtoPaginatedResponse>(url, cancellationToken)
            ?? new ProductDtoPaginatedResponse();
    }

    public async Task<ProductDto?> GetProductAsync(int id, CancellationToken cancellationToken = default)
        => await GetAsync<ProductDto>($"/api/products/{id}", cancellationToken);

    public async Task<List<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        => await GetAsync<List<string>>("/api/products/categories", cancellationToken) ?? [];

    public async Task<PriceDto?> GetLatestPriceAsync(int productId, CancellationToken cancellationToken = default)
    {
        var response = await GetAsync<PriceDtoPaginatedResponse>(
            $"/api/prices?productId={productId}&PageSize=1&sortBy=DateTime&sortDirection=desc",
            cancellationToken);

        return response?.Items.FirstOrDefault();
    }

    public async Task<List<PriceDto>> GetPriceHistoryAsync(
        int productId,
        DateTime? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var start = startDate ?? DateTime.UtcNow.AddYears(-1);
        var allPrices = new List<PriceDto>();
        var pageNumber = 1;

        while (true)
        {
            var url = $"/api/prices?productId={productId}&startDate={start:yyyy-MM-dd}&PageNumber={pageNumber}&PageSize=500&sortBy=DateTime&sortDirection=asc";
            var page = await GetAsync<PriceDtoPaginatedResponse>(url, cancellationToken);
            if (page?.Items.Count is null or 0)
                break;

            allPrices.AddRange(page.Items);
            if (!page.HasNextPage)
                break;

            pageNumber++;
        }

        return allPrices;
    }

    private async Task<T?> GetAsync<T>(string url, CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken);
    }
}
