using Api.model;

namespace api.Repository.Interfaces;

public interface ITrackingRepository
{
    Task<List<TrackingModel>> GetAllAsync();
    Task<TrackingModel> GetByIdAsync(long id);
    Task<TrackingModel> GetByOrderIdAsync(long orderId);
    Task<TrackingModel> GetByCodeAsync(string code);
    Task<TrackingModel> CreateAsync(TrackingModel trackingModel);
    Task UpdateAsync(TrackingModel trackingModel, long trackingId);
    Task DeleteAsync(long trackingId);
}