using Api.data;
using Api.DTOs.OrderItem;
using Api.model;
using api.Services;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;


[ApiController]
[Route("api/Order/{orderId}/item")]
public class OrderItemController : ControllerBase
{
    private readonly OrderItemService orderItemService;

    public OrderItemController(OrderItemService orderItemService)
    {
        this.orderItemService = orderItemService;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderItemModel>>> GetAllByOrder(long orderId)
    {
        var items = await orderItemService.GetAll(orderId);
        return Ok(items);
    }

    [HttpGet("{productId}")]
    public async Task<ActionResult<OrderItemModel>> GetById(long orderId, long productId)
    {
        var item = await orderItemService.GetById(orderId, productId);
        if (item == null)
        {
            return NotFound("Item not found");
        }
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<OrderItemModel>> Create(long orderId, RequestCreateOrderItemDto dto)
    {
        var item = await orderItemService.CreateAsync(dto, orderId);
        return CreatedAtAction(nameof(GetById), new { orderId = item.OrderId, productId = item.ProductId }, item);
    }

    [HttpPatch("{productId}/quantity")]
    public async Task<ActionResult> UpdateQuantity(long orderId, long productId, RequestUpdateOrderItemDto dto)
    {
        await orderItemService.UpdateQuantityAsync(dto, orderId, productId);
        return NoContent();
    }


    [HttpDelete("{productId}")]
    public async Task<ActionResult<OrderItemModel>> Delete(long orderId, long productId)
    {
        await orderItemService.DeleteAsync(orderId, productId);
        return NoContent();
    }
}