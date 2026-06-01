using Logic.DTOs;
using Logic.DTOs.OrderItems;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;
using Logic.Services; // для OrderHelper

namespace Logic.Services.OrderItems;

public class OrderItemService : IOrderItemService
{
    private readonly AppDbContext _context;

    public OrderItemService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<OrderItemDto>> GetAllAsync(int? orderId, int page, int pageSize)
    {
        var query = _context.OrderItems.AsNoTracking();

        if (orderId.HasValue)
            query = query.Where(oi => oi.OrderId == orderId.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(oi => oi.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            })
            .ToListAsync();

        return new PagedResult<OrderItemDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<OrderItemDto> GetByIdAsync(int id)
    {
        var item = await _context.OrderItems
            .AsNoTracking()
            .Include(oi => oi.Product)
            .FirstOrDefaultAsync(oi => oi.Id == id);

        if (item == null)
            throw new NotFoundException($"OrderItem with id {id} not found.");

        return new OrderItemDto
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.Product.Name,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        };
    }

    public async Task<OrderItemDto> CreateAsync(OrderItemCreateDto dto, int orderId)
    {
        // Проверка существования заказа
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
            throw new NotFoundException($"Order with id {orderId} not found.");

        // Проверка товара и остатка
        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null)
            throw new NotFoundException($"Product with id {dto.ProductId} not found.");

        if (dto.Quantity <= 0)
            throw new ValidationException("Quantity must be positive.");
        if (product.Stock < dto.Quantity)
            throw new ValidationException($"Insufficient stock for product '{product.Name}': requested {dto.Quantity}, available {product.Stock}.");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var orderItem = new OrderItem
            {
                OrderId = orderId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = product.UnitPrice
            };
            _context.OrderItems.Add(orderItem);

            product.Stock -= dto.Quantity;
            await _context.SaveChangesAsync();

            // Пересчёт суммы заказа
            await OrderHelper.RecalculateOrderTotalAsync(orderId, _context);

            await transaction.CommitAsync();

            return new OrderItemDto
            {
                Id = orderItem.Id,
                ProductId = orderItem.ProductId,
                ProductName = product.Name,
                Quantity = orderItem.Quantity,
                UnitPrice = orderItem.UnitPrice
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(int id, OrderItemUpdateDto dto)
    {
        if (dto.Quantity <= 0)
            throw new ValidationException("Quantity must be positive.");

        var orderItem = await _context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Product)
            .FirstOrDefaultAsync(oi => oi.Id == id);

        if (orderItem == null)
            throw new NotFoundException($"OrderItem with id {id} not found.");

        var diff = dto.Quantity - orderItem.Quantity;
        if (diff > 0 && orderItem.Product.Stock < diff)
            throw new ValidationException($"Insufficient stock to increase quantity. Available: {orderItem.Product.Stock}, needed additional: {diff}.");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            orderItem.Product.Stock -= diff; // уменьшаем или увеличиваем остаток
            orderItem.Quantity = dto.Quantity;

            await _context.SaveChangesAsync();
            await OrderHelper.RecalculateOrderTotalAsync(orderItem.OrderId, _context);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        var orderItem = await _context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Product)
            .FirstOrDefaultAsync(oi => oi.Id == id);

        if (orderItem == null)
            throw new NotFoundException($"OrderItem with id {id} not found.");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Возвращаем остаток
            orderItem.Product.Stock += orderItem.Quantity;

            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();

            await OrderHelper.RecalculateOrderTotalAsync(orderItem.OrderId, _context);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}