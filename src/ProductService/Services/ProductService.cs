using ProductService.IRepositoryInterface;
using ProductService.Model;

namespace ProductService.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        return await _repository.CreateAsync(product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        return await _repository.UpdateAsync(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<bool> ReduceStockAsync(int productId, int quantity)
    {
        var product = await _repository.GetByIdAsync(productId);

        if (product == null)
            return false;

        if (product.StockQuantity < quantity)
            return false;

        product.StockQuantity -= quantity;

        return await _repository.UpdateAsync(product);
    }

    public async Task<bool> RestoreStockAsync(int productId, int quantity)
    {
        var product = await _repository.GetByIdAsync(productId);

        if (product == null)
            return false;

        product.StockQuantity += quantity;

        return await _repository.UpdateAsync(product);
    }
}