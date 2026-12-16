
using OrderService.DTOs;
using OrderService.IExternalServices;
using OrderService.IOrderServices;
using OrderService.IRepositoryInterface;
using OrderService.Model;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IProductServiceClient _productServiceClient;
    private readonly ICustomerServiceClient _customerServiceClient;


    public OrderService(IOrderRepository repository, IProductServiceClient productServiceClient, ICustomerServiceClient customerServiceClient)
    {
        _repository = repository;
        _productServiceClient = productServiceClient;
        _customerServiceClient = customerServiceClient;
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
        var customer = await _customerServiceClient
        .GetCustomerByIdAsync(orderDto.CustomerId);

        if (customer == null)
        {
            throw new ArgumentException(
                $"Customer with ID {orderDto.CustomerId} was not found.");
        }

        var orderItems = new List<OrderItem>();

        foreach (var item in orderDto.OrderItems)
        {
            // Call ProductService to get product details
            var product = await _productServiceClient.GetProductByIdAsync(item.ProductId);

            if (product == null)
            {
                throw new ArgumentException(
                    $"Product with ID {item.ProductId} was not found.");
            }

            // Check available stock
            if (product.StockQuantity < item.Quantity)
            {
                throw new ArgumentException(
                    $"Insufficient stock for product {item.ProductId}.");
            }

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        var order = new Order
        {
            CustomerId = orderDto.CustomerId,
            OrderDate = DateTime.UtcNow,
            Status = "Pending",
            OrderItems = orderItems
        };

        // Calculate total using actual product prices
        order.TotalAmount = order.OrderItems.Sum(item => item.Quantity * item.UnitPrice);

        // Reduce stock in ProductService
        foreach (var item in order.OrderItems)
        {
            var stockReduced = await _productServiceClient.ReduceStockAsync(
                item.ProductId,
                item.Quantity);

            if (!stockReduced)
            {
                throw new ArgumentException(
                    $"Failed to reduce stock for product {item.ProductId}.");
            }
        }

        // Save order after successful stock reduction
        try
        {
            var createdOrder = await _repository.CreateAsync(order);

            return MapToResponse(createdOrder);
        }
        catch (Exception)
        {
            // Restore stock if order creation fails
            //foreach (var item in order.OrderItems)
            //{
            //    var restored = await _productServiceClient.RestoreStockAsync(
            //        item.ProductId,
            //        item.Quantity);

            //    if (!restored)
            //    {
            //        throw new Exception(
            //            $"Order creation failed and stock restoration failed for product {item.ProductId}.");
            //    }
            //}

            throw;
        }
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
