
using OrderService.DTOs;

namespace OrderService.IOrderServices;

public interface IOrderService
{
    Task<List<OrderResponseDto>> GetAllAsync();

    Task<OrderResponseDto?> GetByIdAsync(int id);

    Task<OrderResponseDto> CreateAsync(CreateOrderDto orderDto);

    Task<bool> UpdateAsync(int id, UpdateOrderStatusDto orderDto);

    Task<bool> DeleteAsync(int id);
}
