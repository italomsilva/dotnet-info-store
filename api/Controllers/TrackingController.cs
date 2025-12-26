using Api.data;
using Api.DTOs.Tracking;
using Api.model;
using api.Services;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrackingController : ControllerBase
{
    private readonly TrackingService  _trackingService;

    public TrackingController(TrackingService trackingService)
    {
        _trackingService = trackingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrackingModel>>> GetAll()
    {
        return Ok(_trackingService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TrackingModel>> GetById(long id)
    {
        var tracking = await _trackingService.GetByIdAsync(id);

        if (tracking == null)
            return NotFound();

        return Ok(tracking);
    }

    [HttpGet("code/{code}")]
    public async Task<ActionResult<TrackingModel>> GetByCode(string code)
    {
        var tracking = await _trackingService.GetByCodeAsync(code);

        if (tracking == null)
            return NotFound();

        return Ok(tracking);
    }

    [HttpPost]
    public async Task<ActionResult<TrackingModel>> Create(RequestCreateTrackingDto dto)
    {
        var newTracking = await _trackingService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = newTracking.Id }, newTracking);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(long id, RequestUpdateTrackingDto dto)
    {
        await _trackingService.UpdateAsync(dto, id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(long id)
    {
        await _trackingService.DeleteAsync(id);
        return NoContent();
    }
}