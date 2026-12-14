
namespace OrderService.DTOs;

public class OrderResponseDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<OrderItemResponseDto> OrderItems { get; set; }
        = new List<OrderItemResponseDto>();
}

public class OrderItemResponseDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal SubTotal { get; set; }
}
