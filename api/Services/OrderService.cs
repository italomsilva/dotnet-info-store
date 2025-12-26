using Api.DTOs.Order;
using Api.model;
using Api.model.enums;
using api.Repository.Interfaces;
using AutoMapper;

namespace api.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public OrderService(IOrderRepository orderRepository, ICustomerRepository customerRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderModel>> FindAllAsync() => await _orderRepository.GetAllAsync();
    

    public async Task<OrderModel> GetByIdAsync(long id) => await _orderRepository.GetByIdAsync(id);

    public async Task<OrderModel> CreateAsync(RequestCreateOrderDto dto)
    {
        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
        if (customer == null)
        {
            throw new Exception("Customer not found");
        }
        OrderModel order = new OrderModel(dto.CustomerId);
        
        await _orderRepository.CreateAsync(order);
        return order;
    }

    public async Task UpdateAsync(RequestUpdateOrderDto dto, long id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
            throw new Exception("Order not found");
       var orderUpdate= _mapper.Map(dto, order);
       await _orderRepository.UpdateAsync(orderUpdate, id);

    }

    public async Task<ResponseFinalizeOrderDto> FinalizeAsync(long id, RequestFinalizeOrderDto dto)
    {
       var order = await _orderRepository.GetByIdAsync(id);
       if  (order == null)
           throw new Exception("Order not found");
       if (order.Status != OrderStatusEnum.Pending)
       {
           throw new Exception("Order status changed");
       }

       if (dto.Discount != null)
       {
           order.Discount += (decimal)dto.Discount;
       }
       
       var totalValue = order.CalculateTotalValue();
       
       order.PaymentMethod = dto.PaymentMethod;

       order.Status = OrderStatusEnum.Paid;

       await _orderRepository.UpdateAsync(order, id);

       return new ResponseFinalizeOrderDto(order.PaymentMethod, totalValue, order.Status);
    }

    public async Task DeleteAsync(long id) =>  await _orderRepository.DeleteAsync(id);
}