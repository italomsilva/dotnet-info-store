using Api.model;

namespace api.Repository.Interfaces;

public interface IOrderRepository
{
    Task<List<OrderModel>> GetAllAsync();
    Task<OrderModel> GetByIdAsync(long orderId);
    Task<OrderModel> CreateAsync(OrderModel order);
    Task UpdateAsync(OrderModel order, long orderId);
    Task DeleteAsync(long orderId);
}