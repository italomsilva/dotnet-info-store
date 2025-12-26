using Api.model;

namespace api.Repository.Interfaces;

public interface IOrderItemRepository
{
    Task<List<OrderItemModel>> GetAllByOrderAsync(long orderId);
    Task<OrderItemModel> GetByIdAsync(long orderId, long productId);
    Task CreateAsync(OrderItemModel orderItemModel);
    Task UpdateQuantityAsync(OrderItemModel orderItemModel, long orderId);
    Task DeleteAsync(long orderId);
    
    
}