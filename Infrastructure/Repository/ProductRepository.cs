using Domain.Filters;
using Domain.IterfaceRepository;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    private readonly AppDbContext _context = dbContext;

    public async Task<bool> AddProductAsync(Product product)
    {
        await _context.Products.AddAsync(product);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return false;

        _context.Products.Remove(product);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateProductAsync(int id, Product product)
    {
        var existing = await _context.Products.FindAsync(id);

        if (existing == null)
        return false;

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Year = product.Year;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Product> GetProductAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        return product!;
    }

    public async Task<(List<Product> Products, int TotalRecords)> GetProductsAsync(ProductFilter filter)
    {
        var query = _context.Products
            .AsNoTracking()
            .AsQueryable();

        // Filter by Name
        if (!string.IsNullOrEmpty(filter.Name))
        {
            query = query.Where(p =>
                p.Name.ToLower().Contains(filter.Name.ToLower()));
        }

        // Filter by Price
        if (filter.Price.HasValue)
        {
            query = query.Where(p => p.Price == filter.Price.Value);
        }

        // Filter by Year
        if (filter.Year.HasValue)
        {
            query = query.Where(p => p.Year == filter.Year.Value);
        }

        // Total Records
        int totalRecords = await query.CountAsync();

        // Pagination
        var products = await query
            .OrderBy(p => p.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (products, totalRecords);
    }
}