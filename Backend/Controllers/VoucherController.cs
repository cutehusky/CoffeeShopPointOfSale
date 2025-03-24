using Backend.Models.DTO;
using Backend.Models.DTOMapping;
using Backend.Services;
using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VoucherController: Controller
{
    private readonly ILogger<TestController> _logger;
    private VoucherService _voucherService;

    public VoucherController(ILogger<TestController> logger, 
        VoucherService voucherService)
    {
        _logger = logger;
        _voucherService = voucherService;
    }

    
    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll([FromQuery] int limit,[FromQuery] int offset)
    {
        var vouchers = await _voucherService.GetAll(offset, limit);
        return Ok(vouchers);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] VoucherDTO data)
    {
        var res = await _voucherService.Add(data);
        return Ok(res);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] VoucherDTO data)
    {
        var voucher = await _voucherService.Update(data);
        return Ok(voucher);
    }
    

    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var voucher = await _voucherService.DeleteById(uid);
            return Ok(voucher);
        }
        return BadRequest("Invalid id");
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (Guid.TryParse(id, out var uid))
        {
            var voucher = await _voucherService.GetById(uid);
            return Ok(voucher);
        }
        return BadRequest("Invalid id");
    }
}