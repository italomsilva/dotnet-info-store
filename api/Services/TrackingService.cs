using Api.DTOs.Tracking;
using Api.model;
using api.Repository;
using api.Repository.Interfaces;
using AutoMapper;

namespace api.Services;

public class TrackingService
{
    private readonly ITrackingRepository _trackingRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public TrackingService(ITrackingRepository trackingRepository, IOrderRepository orderRepository, IMapper mapper)
    {
        _trackingRepository = trackingRepository;
        _orderRepository = orderRepository;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<TrackingModel>> GetAllAsync() => await _trackingRepository.GetAllAsync();
    
    public async Task<TrackingModel> GetByIdAsync(long id) => await _trackingRepository.GetByIdAsync(id);
    
    public async Task<TrackingModel> GetByCodeAsync(string code) => await _trackingRepository.GetByCodeAsync(code);

    public async Task<TrackingModel> CreateAsync(RequestCreateTrackingDto dto)
    {
        var order = await _orderRepository.GetByIdAsync(dto.OrderId);
        if (order == null)
        {
            throw new Exception("Order not found");
        }

        var hasTracking = await _trackingRepository.GetByOrderIdAsync(dto.OrderId);
        if (hasTracking != null)
        {
            throw new Exception("Tracking already exists");
        }
        var newTracking = _mapper.Map<TrackingModel>(dto);
        await _trackingRepository.CreateAsync(newTracking);
        return newTracking;
    }

    public async Task UpdateAsync(RequestUpdateTrackingDto dto, long id)
    {
        var tracking = await _trackingRepository.GetByIdAsync(id);
        if(tracking == null)
            throw new Exception("Tracking not found");
        _mapper.Map(dto, tracking);
        await _trackingRepository.UpdateAsync(tracking, id);
    }

    public async Task DeleteAsync(long id) => await _trackingRepository.DeleteAsync(id);
}