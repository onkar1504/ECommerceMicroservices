using OrderService.DTOs;
using OrderService.DTOS;

namespace OrderService.IExternalServices;

public interface IProductServiceClient
{
    Task<ProductResponseDto?> GetProductByIdAsync(int productId);
    Task<bool> ReduceStockAsync(int productId, int quantity);
    Task<bool> RestoreStockAsync(int productId, int quantity);

}