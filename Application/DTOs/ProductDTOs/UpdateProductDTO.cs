using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Product;

public class UpdateProductDto
{
    [Required]
    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public int Year { get; set; }
}