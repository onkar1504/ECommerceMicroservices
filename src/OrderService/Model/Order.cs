namespace OrderService.Model
{
    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";

        // One order can have multiple order items
        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
