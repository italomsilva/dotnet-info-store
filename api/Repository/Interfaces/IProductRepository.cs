using Api.model;

namespace api.Repository.Interfaces;

public interface IProductRepository
{
    Task<List<ProductModel>> GetAllAsync();
    Task<ProductModel> GetByIdAsync(long id);
    Task<ProductModel> CreateAsync(ProductModel product);
    Task UpdateAsync(ProductModel product, long productId);
    Task DeleteAsync(long productId);
}