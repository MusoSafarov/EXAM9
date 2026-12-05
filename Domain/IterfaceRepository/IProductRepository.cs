using Domain.Filters;
using Domain.Models;

namespace Domain.IterfaceRepository;

public interface IProductRepository
{
    Task<bool> AddProductAsync(Product product);
    Task<bool> DeleteProductAsync(int id);
    Task<bool> UpdateProductAsync(int id, Product product);
    Task<Product> GetProductAsync(int id);
    Task<(List<Product> Products, int TotalRecords)> GetProductsAsync(ProductFilter filter);
}
