using OrderService.DTOs;
using OrderService.DTOS;

namespace OrderService.IExternalServices;

public interface IProductServiceClient
{
    Task<ProductResponseDto?> GetProductByIdAsync(int productId);
}