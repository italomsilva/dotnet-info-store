using Api.data;
using Api.model;
using api.Repository.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class TrackingRepository : ITrackingRepository
{
    private readonly AppDbContext _context;
    
    private readonly IMapper _mapper;

    public TrackingRepository(AppDbContext context,  IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<List<TrackingModel>> GetAllAsync()
    {
        return  await _context.Trackings.ToListAsync();
    }

    public async Task<TrackingModel> GetByIdAsync(long id)
    {
        return await _context.Trackings.FindAsync(id);
    }

    public async Task<TrackingModel> GetByOrderIdAsync(long orderId)
    {
        return await _context.Trackings.FirstOrDefaultAsync(t => t.OrderId == orderId);
    }

    public async Task<TrackingModel> GetByCodeAsync(string code)
    {
        return await _context.Trackings
            .FirstOrDefaultAsync(t => t.TrackingCode == code);
    }

    public async Task<TrackingModel> CreateAsync(TrackingModel trackingModel)
    {
        await _context.Trackings.AddAsync(trackingModel);
        await _context.SaveChangesAsync();
        return trackingModel;
    }

    public async Task UpdateAsync(TrackingModel trackingModel, long trackingId)
    {
        var  tracking = await _context.Trackings.FindAsync(trackingId);
        if (tracking == null)
        {
            throw new KeyNotFoundException("tracking não encontrado");
        }
        _mapper.Map(trackingModel, tracking);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long trackingId)
    {
        var tracking = await _context.Trackings.FindAsync(trackingId);
        if (tracking == null)
            throw new KeyNotFoundException("tracking não encontrado");
        _context.Trackings.Remove(tracking);
        await _context.SaveChangesAsync();
    }
}