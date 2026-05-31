using Logic.DTOs;
using Logic.DTOs.OrderItems;
using Logic.DTOs.Orders;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;

namespace Logic.Services.Orders;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<OrderDto>> GetAllAsync(
        int? customerId, DateTime? from, DateTime? to, int page, int pageSize)
    {
        var query = _context.Orders.AsNoTracking();

        if (customerId.HasValue)
            query = query.Where(o => o.CustomerId == customerId.Value);
        if (from.HasValue)
            query = query.Where(o => o.OrderDate >= from.Value);
        if (to.HasValue)
            query = query.Where(o => o.OrderDate <= to.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer.Name,
                Items = o.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            })
            .ToListAsync();

        return new PagedResult<OrderDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<OrderDto> GetByIdAsync(int id)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            throw new NotFoundException($"Order with id {id} not found.");

        return new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer.Name,
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };
    }

    public async Task<OrderDto> CreateAsync(OrderCreateDto dto)
    {
        // Проверка существования покупателя
        var customerExists = await _context.Customers.AnyAsync(c => c.Id == dto.CustomerId);
        if (!customerExists)
            throw new ValidationException($"Customer with id {dto.CustomerId} not found.");

        if (dto.Items == null || dto.Items.Count == 0)
            throw new ValidationException("Order must contain at least one item.");

        // Проверка товаров и остатков
        var productIds = dto.Items.Select(i => i.ProductId).ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync();

        if (products.Count != productIds.Distinct().Count())
            throw new ValidationException("Some products not found.");

        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
                throw new ValidationException($"Quantity must be positive for product {item.ProductId}.");
            var product = products.First(p => p.Id == item.ProductId);
            if (product.Stock < item.Quantity)
                throw new ValidationException($"Insufficient stock for product '{product.Name}': requested {item.Quantity}, available {product.Stock}.");
        }

        // Транзакция
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Создаём заказ
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = 0 // временно
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // чтобы получить order.Id

            decimal totalAmount = 0;
            foreach (var item in dto.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.UnitPrice // фиксируем цену на момент заказа
                };
                _context.OrderItems.Add(orderItem);

                // Уменьшаем остаток
                product.Stock -= item.Quantity;
                totalAmount += item.Quantity * product.UnitPrice;
            }

            order.TotalAmount = totalAmount;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetByIdAsync(order.Id);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateDateAsync(int id, OrderUpdateDto dto)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            throw new NotFoundException($"Order with id {id} not found.");

        order.OrderDate = dto.OrderDate;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            throw new NotFoundException($"Order with id {id} not found.");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Возвращаем остатки товаров
            foreach (var item in order.OrderItems)
            {
                item.Product.Stock += item.Quantity;
            }

            _context.Orders.Remove(order); // каскадно удалит OrderItems? У нас cascade включён, но мы уже загрузили элементы, EF может попытаться удалить их отдельно. Всё равно сработает.
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}