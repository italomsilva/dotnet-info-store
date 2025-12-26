using Api.data;
using Api.model;
using api.Repository.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;
    
    private readonly IMapper _mapper;

    public CustomerRepository(AppDbContext context,  IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<List<CustomerModel>> GetAllAsync()
    {
        return await _context.Customers.ToListAsync();
    }
    
    public async Task<CustomerModel> GetByIdAsync(long id)
    {
        return await _context.Customers.FindAsync(id);
    }

    public async Task CreateAsync(CustomerModel customer)
    {
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CustomerModel customer, long id)
    {
        var customerToUpdate = await _context.Customers.FindAsync(id);

        if (customerToUpdate == null)
            throw new KeyNotFoundException("Cliente não encontrado");

        customerToUpdate.Update(
            customer.Name,
            customer.Email,
            customer.Phone,
            customer.Address
        );
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer is null)
            throw new KeyNotFoundException("Cliente não encontrado");

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
    }
}