using Api.data;
using Api.DTOs.Order;
using Api.model;
using Api.model.enums;
using api.Services;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrderController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderModel>>> GetAll()
    {
        return Ok(await _orderService.FindAllAsync());
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<OrderModel>> GetById(long id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order == null)
            return NotFound(null);

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderModel>> Create(RequestCreateOrderDto dto)
    {
        var order = await _orderService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult> Update(long id, RequestUpdateOrderDto dto)
    {
        await _orderService.UpdateAsync(dto, id);
        return NoContent();
    }

    [HttpPatch("{id}/finalize")]
    public async Task<ActionResult<ResponseFinalizeOrderDto>> finalizeOrder(long id, RequestFinalizeOrderDto dto)
    {
        var response = await _orderService.FinalizeAsync(id, dto);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(long id)
    {
        await _orderService.DeleteAsync(id);
        return NoContent();
    }
}