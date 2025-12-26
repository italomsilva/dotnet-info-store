using Api.data;
using Api.model;
using api.Repository.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    
    private readonly IMapper _mapper;

    public ProductRepository(AppDbContext context,  IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<List<ProductModel>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<ProductModel> GetByIdAsync(long id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<ProductModel> CreateAsync(ProductModel product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(ProductModel product, long productId)
    {
        var productToUpdate = await _context.Products.FindAsync(productId);

        if (productToUpdate == null)
        {
            throw new KeyNotFoundException("Produto não encontrado");
        }

        _mapper.Map(product, productToUpdate);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            throw new KeyNotFoundException("Produto não encontrado");
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}