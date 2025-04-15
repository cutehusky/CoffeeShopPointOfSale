using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController : Controller
{
    private readonly ILogger<OrderController> _logger;
    private readonly OrderService _orderService;

    public OrderController(ILogger<OrderController> logger, OrderService orderService)
    {
        _logger = logger;
        _orderService = orderService;
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] OrderDTO order)
    {
        Console.WriteLine("test");
        var createdOrder = await _orderService.Add(order);
        return Ok(new ActionResponse<bool> { Result = createdOrder });
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int limit, 
        [FromQuery] int offset,
        [FromQuery] OrderStatusFilter filter = OrderStatusFilter.All)
    {
        var orders = await _orderService.GetAll(offset, limit, (int) filter);
        return Ok(new GetAllResponse<OrderDTO>
        {
            Result = orders,
            Total = await _orderService.Count((int) filter)
        });
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (Guid.TryParse(id, out var uid))
        {
            var order = await _orderService.GetById(uid);
            return Ok(order);
        }
        return BadRequest("Invalid order ID");
    }

    [HttpGet("by-date-range")]
    public async Task<IActionResult> GetByDateRangeAsync([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        DateTime start = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
        DateTime end = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);

        var orders = await _orderService.GetByDateRangeAsync(start, end);

        return Ok(new GetAllResponse<OrderDTO>
        {
            Result = orders,
            //Total = await _orderService.Count(0)
        });
    }


    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] OrderDTO order)
    {
        var updatedOrder = await _orderService.Update(order);
        return Ok(new ActionResponse<bool> { Result = updatedOrder });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var res = await _orderService.DeleteById(uid);
            return Ok(new ActionResponse<bool> { Result = res });
        }
        return BadRequest("Invalid order ID");
    }
}
