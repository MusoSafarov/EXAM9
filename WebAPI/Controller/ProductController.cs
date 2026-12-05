
using Application.DTOs.Product;
using Application.Interfaces.Services;
using Application.InterfacesService;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    // Anonymous + User + Admin
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetProducts(
        [FromQuery] ProductFilter? filter)
    {
        var res = await _productService.GetProductsAsync(filter);

        return Ok(res);
    }

    // User + Admin
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetProduct(int id)
    {
        var res = await _productService.GetProductAsync(id);

        return StatusCode((int)res.StatusCode, res);
    }

    // User + Admin
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddProduct(CreateProductDto product)
    {
        var res = await _productService.AddProductAsync(product);

        return StatusCode((int)res.StatusCode, res);
    }

    // Admin only
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateProduct(
        int id, UpdateProductDto product)
    {
        var res = await _productService.UpdateProductAsync(id, product);

        return StatusCode((int)res.StatusCode, res);
    }

    // Admin only
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var res = await _productService.DeleteProductAsync(id);

        return StatusCode((int)res.StatusCode, res);
    }
}
