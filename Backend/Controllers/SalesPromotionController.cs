using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SalesPromotionController: Controller
{
    private readonly ILogger<SalesPromotionController> _logger;
    private ISalesPromotionService _salesPromotionService;

    public SalesPromotionController(ILogger<SalesPromotionController> logger, 
        ISalesPromotionService salesPromotionService)
    {
        _logger = logger;
        _salesPromotionService = salesPromotionService;
    }

    
    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int limit,
        [FromQuery] int offset,
        [FromQuery] PromotionStatusFilter filter = PromotionStatusFilter.All)
    {
        var salesPromotion = await _salesPromotionService.GetAll(offset, limit, (int) filter);
        return Ok(new GetAllResponse<SalesPromotionDTO>
        {
            Result = salesPromotion,
            Total = await _salesPromotionService.Count((int) filter)
        });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] SalesPromotionDTO data)
    {
        var res = await _salesPromotionService.Add(data);
        return Ok(new ActionResponse<bool>(){Result = res});
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] SalesPromotionDTO data)
    {
        var res = await _salesPromotionService.Update(data);
        return Ok(new ActionResponse<bool>(){Result = res});
    }
    

    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var res = await _salesPromotionService.DeleteById(uid);
            return Ok(new  ActionResponse<bool>(){Result = res});
        }
        return BadRequest("Invalid id");
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (Guid.TryParse(id, out var uid))
        {
            var salesPromotion = await _salesPromotionService.GetById(uid);
            return Ok(salesPromotion);
        }
        return BadRequest("Invalid id");
    }
}