using System.Net;
using System.Net.Http.Json;
using OrderService.DTOs;
using OrderService.IExternalServices;

namespace OrderService.ExternalServices;

public class CustomerServiceClient : ICustomerServiceClient
{
    private readonly HttpClient _httpClient;

    public CustomerServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int customerId)
    {
        var response = await _httpClient.GetAsync($"api/Customers/{customerId}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CustomerResponseDto>();
    }
}