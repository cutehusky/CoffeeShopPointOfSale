using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VoucherController : Controller
{
    private readonly ILogger<VoucherController> _logger;
    private IVoucherService _voucherService;

    public VoucherController(ILogger<VoucherController> logger,
        IVoucherService voucherService)
    {
        _logger = logger;
        _voucherService = voucherService;
    }


    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int limit, 
        [FromQuery] int offset,
        [FromQuery] VoucherStatusFilter filter = VoucherStatusFilter.All)
    {
        var vouchers = await _voucherService.GetAll(offset, limit, (int) filter);
        return Ok(new GetAllResponse<VoucherDTO>
        {
            Result = vouchers,
            Total = await _voucherService.Count((int) filter)
        });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] VoucherDTO data)
    {
        var res = await _voucherService.Add(data);
        return Ok(new ActionResponse<bool>() { Result = res });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] VoucherDTO data)
    {
        var voucher = await _voucherService.Update(data);
        return Ok(new ActionResponse<bool>() { Result = voucher });
    }


    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var res = await _voucherService.DeleteById(uid);
            return Ok(new ActionResponse<bool>() { Result = res });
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

    [HttpGet("[action]")]
    public async Task<IActionResult> GetByCode([FromQuery] string code)
    {
        var voucher = await _voucherService.GetByCode(code);
        return Ok(voucher);
    }
}