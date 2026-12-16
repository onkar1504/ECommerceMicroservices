using Microsoft.AspNetCore.Mvc;
using ProductService.DTO;
using ProductService.DTOs;
using ProductService.Model;
using ProductService.Services;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // GET: api/products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllAsync();

        return Ok(products);
    }

    // GET: api/products/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        var createdProduct = await _service.CreateAsync(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdProduct.Id },
            createdProduct);
    }

    // PUT: api/products/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (id != product.Id)
            return BadRequest("ID mismatch.");

        var updated = await _service.UpdateAsync(product);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // PATCH: api/products/1/reduce-stock
    [HttpPatch("{id}/reduce-stock")]
    public async Task<IActionResult> ReduceStock(int id,[FromBody] ReduceStockDto dto)
    {
        var updated = await _service.ReduceStockAsync(id, dto.Quantity);

        if (!updated)
            return BadRequest("Product not found or insufficient stock.");

        return Ok("Stock reduced successfully.");
    }

    // PATCH: api/products/1/restore-stock
    [HttpPatch("{id}/restore-stock")]
    public async Task<IActionResult> RestoreStock(
        int id,
        [FromBody] RestoreStockDto dto)
    {
        var restored = await _service.RestoreStockAsync(id, dto.Quantity);

        if (!restored)
            return NotFound("Product not found.");

        return Ok("Stock restored successfully.");
    }

    // DELETE: api/products/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}