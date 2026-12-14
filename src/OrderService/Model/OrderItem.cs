using System.Text.Json.Serialization;

namespace OrderService.Model
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        // Navigation property
        [JsonIgnore]
        public Order? Order { get; set; }
    }
}
