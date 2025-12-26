using Api.DTOs.Order;
using Api.DTOs.OrderItem;
using Api.model;
using api.Repository;
using api.Repository.Interfaces;

namespace api.Services;

public class OrderItemService
{
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public OrderItemService(IOrderItemRepository orderItemRepository, IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderItemRepository = orderItemRepository;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<OrderItemModel>> GetAll(long orderId) => await _orderItemRepository.GetAllByOrderAsync(orderId);
    

    public async Task<OrderItemModel> GetById(long orderId, long productId) => await _orderItemRepository.GetByIdAsync(orderId, productId);


    public async Task<OrderItemModel> CreateAsync(RequestCreateOrderItemDto dto, long orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new KeyNotFoundException("Pedido não encontrado");

        var product = await _productRepository.GetByIdAsync(dto.ProductId);
        if (product == null)
            throw new KeyNotFoundException("Produto não encontrado");

        if (dto.Quantity > product.StockQuantity)
            throw new InvalidOperationException(
                "A quantidade solicitada excede o estoque disponível");
        
        product.DecreaseStock(dto.Quantity);
        await _productRepository.UpdateAsync(product, product.Id);
        
        var orderItem = new OrderItemModel(
            orderId,
            dto.ProductId,
            dto.Quantity
        );

        await _orderItemRepository.CreateAsync(orderItem);

        return orderItem;
    }

    public async Task UpdateQuantityAsync(RequestUpdateOrderItemDto dto, long orderId, long productId)
    {
        var item = await _orderItemRepository.GetByIdAsync(orderId, productId);
        if (item == null)
            throw new KeyNotFoundException("item não encontrado");

        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            throw new KeyNotFoundException("Produto não encontrado");
        
        if (dto.Quantity == 0)
        {
           await _orderItemRepository.DeleteAsync(orderId);
        }
        
        int delta = dto.Quantity - item.Quantity;
        
        if (delta > item.Product.StockQuantity)
        {
            throw new Exception("The requested additional quantity exceeds available stock.");
        }

        if (delta < 0)
        {
            product.IncreaseStock(delta*-1);
        } else
        {
            product.DecreaseStock(delta);
        }
        item.Quantity = dto.Quantity;
        await _productRepository.UpdateAsync(product, product.Id);
        await _orderItemRepository.UpdateQuantityAsync(new OrderItemModel(orderId, productId, item.Quantity), orderId);
    }

    public async Task DeleteAsync(long orderId, long productId)
    {
        var item = await _orderItemRepository.GetByIdAsync(orderId, productId);
        if (item == null)
            throw new KeyNotFoundException("item não encontrado");

        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            throw new KeyNotFoundException("Produto não encontrado");
        
        product.IncreaseStock(item.Quantity);
        await _productRepository.UpdateAsync(product, product.Id);
        await _orderItemRepository.DeleteAsync(orderId);
    }
    
    
}