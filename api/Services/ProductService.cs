using Api.DTOs.Product;
using Api.model;
using api.Repository.Interfaces;
using AutoMapper;

namespace api.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductModel>> GetAllAsync() => await _productRepository.GetAllAsync();
    
    public async Task<ProductModel> GetByIdAsync(long id) => await _productRepository.GetByIdAsync(id);

    public async Task<ProductModel> CreateAsync(RequestCreateProductDto dto)
    {
        var product = dto.ToProductModel();
        await _productRepository.CreateAsync(product);
        return product;
    }

    public async Task UpdateAsync(RequestUpdateProductDto dto, long id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            throw new Exception("Product not found");
        _mapper.Map(dto, product);
        await _productRepository.UpdateAsync(product, id);
    }
    
    public async Task DeleteAsync(long id) => await _productRepository.DeleteAsync(id);
}