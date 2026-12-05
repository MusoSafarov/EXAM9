using Application.DTOs.Product;
using Application.Reponses;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces.Services;

public interface IProductService
{
    Task<AppiResponse<bool>> AddProductAsync(CreateProductDto product);

    Task<AppiResponse<bool>> UpdateProductAsync(int id, UpdateProductDto product);

    Task<AppiResponse<bool>> DeleteProductAsync(int id);

    Task<AppiResponse<ProductDto>> GetProductAsync(int id);

    Task<PagedResponse<List<ProductDto>>> GetProductsAsync(ProductFilter? filter);
}
