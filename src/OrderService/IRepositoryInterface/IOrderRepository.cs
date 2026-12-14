using OrderService.Model;

namespace OrderService.IRepositoryInterface
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync();

        Task<Order?> GetByIdAsync(int id);

        Task<Order> CreateAsync(Order order);

        Task<bool> UpdateAsync(Order order);

        Task<bool> DeleteAsync(int id);
    }
}
