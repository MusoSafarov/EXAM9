using Application.DTOs.Product;
using Application.Interfaces.Services;
using Application.Reponses;
using Application.Responses;
using Domain.Filters;
using Domain.IterfaceRepository;
using Domain.Models;
using System.Net;

namespace Application.Service;

public class ProductService(IProductRepository productRepository) : IProductService
{
    private readonly IProductRepository repo = productRepository;

    public async Task<AppiResponse<bool>> AddProductAsync(CreateProductDto createProduct)
    {
        var product = new Product
        {
            Name = createProduct.Name,
            Price = createProduct.Price,
            Year = createProduct.Year
        };

        var res = await repo.AddProductAsync(product);

        return res == true
        ? new AppiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new AppiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<AppiResponse<bool>> DeleteProductAsync(int id)
    {
        var res = await repo.DeleteProductAsync(id);

        return res == true
        ? new AppiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new AppiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<AppiResponse<bool>> UpdateProductAsync(int id, UpdateProductDto updateProduct)
    {
        var product = new Product
        {
            Name = updateProduct.Name,
            Price = updateProduct.Price,
            Year = updateProduct.Year
        };

        var res = await repo.UpdateProductAsync(id, product);

        return res == true
        ? new AppiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new AppiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<AppiResponse<ProductDto>> GetProductAsync(int id)
    {
        var res = await repo.GetProductAsync(id);

        if (res == null)
            return new AppiResponse<ProductDto>(
                HttpStatusCode.NotFound, "Product not found.");

        var product = new ProductDto
        {
            Id = res.Id,
            Name = res.Name,
            Price = res.Price,
            Year = res.Year
        };

        return new AppiResponse<ProductDto>(
            HttpStatusCode.OK, "Product found.", product);
    }

    public async Task<PagedResponse<List<ProductDto>>> GetProductsAsync(ProductFilter? filter)
    {
        filter ??= new ProductFilter();

        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (products, totalRecords) = await repo.GetProductsAsync(filter);

        var productList = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Year = p.Year
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);

        return new PagedResponse<List<ProductDto>>()
        {
            Data = productList,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }
}
