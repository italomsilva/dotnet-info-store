using Api.data;
using Api.model;
using api.Repository.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    
    private readonly IMapper _mapper;

    public OrderRepository(AppDbContext context,  IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    
    public async Task<List<OrderModel>> GetAllAsync()
    {
        return await _context.Orders.Include(order => order.Customer).ToListAsync();
    }

    public async Task<OrderModel> GetByIdAsync(long orderId)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Tracking)
            .Include(o => o.Products)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null)
        {
            return null;
        }
        return order;
    }

    public async Task<OrderModel> CreateAsync(OrderModel order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task UpdateAsync(OrderModel order, long orderId)
    {
        var orderDb = await _context.Orders.FindAsync(orderId);

        if (orderDb == null)
        {
            throw new KeyNotFoundException("Pedido não encontrado");
        }
        _mapper.Map(order, orderDb);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
        {
            throw new KeyNotFoundException("Pedido não encontrado");
        }
        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
    }
}