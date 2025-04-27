using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;


[Route("api/[controller]")]
[ApiController]
public class DeviceController: Controller
{
    private readonly ILogger<DeviceController> _logger;
    private IDeviceService _deviceService;

    public DeviceController(ILogger<DeviceController> logger, 
        IDeviceService deviceService)
    {
        _logger = logger;
        _deviceService = deviceService;
    }

    
    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int limit,
        [FromQuery] int offset,
        [FromQuery] DeviceStatusFilter filter = DeviceStatusFilter.All)
    {
        var vouchers = await _deviceService.GetAll(offset, limit, (int) filter);
        return Ok(new GetAllResponse<DeviceDTO>
        {
            Result = vouchers,
            Total = await _deviceService.Count((int) filter)
        });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] DeviceDTO data)
    {
        var res = await _deviceService.Add(data);
        return Ok(new ActionResponse<bool>(){Result = res});
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] DeviceDTO data)
    {
        var res = await _deviceService.Update(data);
        return Ok(new ActionResponse<bool>(){Result = res});
    }
    

    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var res = await _deviceService.DeleteById(uid);
            return Ok(new  ActionResponse<bool>(){Result = res});
        }
        return BadRequest("Invalid id");
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (Guid.TryParse(id, out var uid))
        {
            var device = await _deviceService.GetById(uid);
            return Ok(device);
        }
        return BadRequest("Invalid id");
    }
}