using Logic.DTOs;
using Logic.DTOs.Products;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;

namespace Logic.Services.Products;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProductDto>> GetAllAsync(int page, int pageSize)
    {
        var query = _context.Products.AsNoTracking();
        var total = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                UnitPrice = p.UnitPrice,
                Stock = p.Stock
            })
            .ToListAsync();

        return new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            throw new NotFoundException($"Product with id {id} not found.");

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            UnitPrice = product.UnitPrice,
            Stock = product.Stock
        };
    }

    public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Name is required.");
        if (dto.UnitPrice < 0)
            throw new ValidationException("Unit price cannot be negative.");
        if (dto.Stock < 0)
            throw new ValidationException("Stock cannot be negative.");

        var product = new Product
        {
            Name = dto.Name,
            UnitPrice = dto.UnitPrice,
            Stock = dto.Stock
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            UnitPrice = product.UnitPrice,
            Stock = product.Stock
        };
    }

    public async Task UpdateAsync(int id, ProductUpdateDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            throw new NotFoundException($"Product with id {id} not found.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Name is required.");
        if (dto.UnitPrice < 0)
            throw new ValidationException("Unit price cannot be negative.");
        if (dto.Stock < 0)
            throw new ValidationException("Stock cannot be negative.");

        product.Name = dto.Name;
        product.UnitPrice = dto.UnitPrice;
        product.Stock = dto.Stock;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.OrderItems)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            throw new NotFoundException($"Product with id {id} not found.");

        if (product.OrderItems.Any())
            throw new ConflictException($"Cannot delete product {id} because it is referenced in order items.");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}