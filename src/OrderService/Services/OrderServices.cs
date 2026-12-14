
using OrderService.DTOs;
using OrderService.IOrderServices;
using OrderService.IRepositoryInterface;
using OrderService.Model;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderResponseDto>> GetAllAsync()
    {
        var orders = await _repository.GetAllAsync();

        return orders.Select(MapToResponse).ToList();
    }

    public async Task<OrderResponseDto?> GetByIdAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id);

        if (order == null)
            return null;

        return MapToResponse(order);
    }

    public async Task<OrderResponseDto> CreateAsync(CreateOrderDto orderDto)
    {
        var order = new Order
        {
            CustomerId = orderDto.CustomerId,
            OrderDate = DateTime.UtcNow,
            Status = "Pending",

            OrderItems = orderDto.OrderItems.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,

                // Temporary price until ProductService integration
                UnitPrice = 100
            }).ToList()
        };

        order.TotalAmount = order.OrderItems.Sum(
            item => item.Quantity * item.UnitPrice);

        var createdOrder = await _repository.CreateAsync(order);

        return MapToResponse(createdOrder);
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderStatusDto orderDto)
    {
        var order = await _repository.GetByIdAsync(id);

        if (order == null)
            return false;

        var allowedStatuses = new[]
        {
        "Pending",
        "Processing",
        "Shipped",
        "Delivered",
        "Cancelled"
    };

        if (!allowedStatuses.Contains(orderDto.Status))
            throw new ArgumentException("Invalid order status.");

        order.Status = orderDto.Status;

        return await _repository.UpdateAsync(order);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }


    private static OrderResponseDto MapToResponse(Order order)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status,

            OrderItems = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    SubTotal = item.Quantity * item.UnitPrice
                }).ToList()
        };
    }
}
