using OrderService.DTOs;

namespace OrderService.IExternalServices;

public interface ICustomerServiceClient
{
    Task<CustomerResponseDto?> GetCustomerByIdAsync(int customerId);
}