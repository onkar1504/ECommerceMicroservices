using System.ComponentModel.DataAnnotations;

namespace ProductService.DTOs;

public class ReduceStockDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}