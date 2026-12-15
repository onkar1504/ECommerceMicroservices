using System.Net;
using System.Net.Http.Json;
using OrderService.DTOs;
using OrderService.DTOS;
using OrderService.IExternalServices;

namespace OrderService.ExternalServices;

public class ProductServiceClient : IProductServiceClient
{
    private readonly HttpClient _httpClient;

    public ProductServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(int productId)
    {
        var response = await _httpClient.GetAsync($"api/Products/{productId}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ProductResponseDto>();
    }
}