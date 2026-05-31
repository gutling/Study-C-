using Logic.DTOs;
using Logic.DTOs.Customers;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;

namespace Logic.Services.Customers;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CustomerDto>> GetAllAsync(int page, int pageSize)
    {
        var query = _context.Customers.AsNoTracking();
        var total = await query.CountAsync();
        var items = await query
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                RegistrationDate = c.RegistrationDate
            })
            .ToListAsync();

        return new PagedResult<CustomerDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<CustomerDto> GetByIdAsync(int id)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .Include(c => c.Orders)
                .ThenInclude(o => o.OrderItems) // чтобы посчитать ItemsCount
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            throw new NotFoundException($"Customer with id {id} not found.");

        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            RegistrationDate = customer.RegistrationDate,
            Orders = customer.Orders.Select(o => new OrderSummaryDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                ItemsCount = o.OrderItems.Count
            }).ToList()
        };
    }

    public async Task<CustomerDto> CreateAsync(CustomerCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Name is required.");
        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ValidationException("Email is required.");

        if (await _context.Customers.AnyAsync(c => c.Email == dto.Email))
            throw new ConflictException($"Customer with email '{dto.Email}' already exists.");

        var customer = new Customer
        {
            Name = dto.Name,
            Email = dto.Email,
            RegistrationDate = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            RegistrationDate = customer.RegistrationDate
        };
    }

    public async Task UpdateAsync(int id, CustomerUpdateDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
            throw new NotFoundException($"Customer with id {id} not found.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Name is required.");
        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ValidationException("Email is required.");

        if (await _context.Customers.AnyAsync(c => c.Email == dto.Email && c.Id != id))
            throw new ConflictException($"Customer with email '{dto.Email}' already exists.");

        customer.Name = dto.Name;
        customer.Email = dto.Email;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            throw new NotFoundException($"Customer with id {id} not found.");

        if (customer.Orders.Any())
            throw new ConflictException($"Cannot delete customer {id} because they have orders.");

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
    }
}