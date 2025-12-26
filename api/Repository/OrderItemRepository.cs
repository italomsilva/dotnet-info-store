using Api.data;
using Api.model;
using api.Repository.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class OrderItemRepository :  IOrderItemRepository
{
    private readonly AppDbContext _context;
    
    private readonly IMapper _mapper;

    public OrderItemRepository(AppDbContext context,  IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<List<OrderItemModel>> GetAllByOrderAsync(long orderId)
    {
        return await _context.OrderItems
            .Where(oi => oi.OrderId == orderId)
            .Include(oi => oi.Product)
            .ToListAsync();
    }

    public async  Task<OrderItemModel> GetByIdAsync(long orderId, long productId)
    {
        return await _context.OrderItems
            .Include(oi => oi.Product)
            .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.ProductId == productId);
    }

    public async Task CreateAsync(OrderItemModel orderItemModel)
    {
        await _context.OrderItems.AddAsync(orderItemModel);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateQuantityAsync(OrderItemModel orderItemModel, long orderId)
    {
        var orderItemDb = await _context.OrderItems
            .FirstOrDefaultAsync(oi =>
                oi.OrderId == orderId &&
                oi.ProductId == orderItemModel.ProductId);

        if (orderItemDb is null)
            throw new KeyNotFoundException("Item do pedido não encontrado");

        orderItemDb.Quantity = orderItemModel.Quantity;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long orderItemId)
    {
        var orderDb = await _context.OrderItems.FindAsync(orderItemId);
        if (orderDb is null)
            throw new KeyNotFoundException("Item do pedido não encontrado");
        _context.Remove(orderDb);
        await _context.SaveChangesAsync();
    }
}