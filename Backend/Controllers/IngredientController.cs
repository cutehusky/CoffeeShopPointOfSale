using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IngredientController : Controller
{
    private readonly ILogger<IngredientController> _logger;
    private IIngredientService _ingredientService;

    public IngredientController(ILogger<IngredientController> logger,
        IIngredientService ingredientService)
    {
        _logger = logger;
        _ingredientService = ingredientService;
    }


    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int limit, 
        [FromQuery] int offset,
        [FromQuery] IngredientStatusFilter filter = IngredientStatusFilter.All)
    {
        var ingredients = await _ingredientService.GetAll(offset, limit, (int) filter);
        return Ok(new GetAllResponse<IngredientDTO>
        {
            Result = ingredients,
            Total = await _ingredientService.Count((int) filter)
        });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] IngredientDTO data)
    {
        var res = await _ingredientService.Add(data);
        return Ok(new ActionResponse<bool>() { Result = res });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] IngredientDTO data)
    {
        var ingredient = await _ingredientService.Update(data);
        return Ok(new ActionResponse<bool>() { Result = ingredient });
    }


    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var res = await _ingredientService.DeleteById(uid);
            return Ok(new ActionResponse<bool>() { Result = res });
        }
        return BadRequest("Invalid id");
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (Guid.TryParse(id, out var uid))
        {
            var ingredient = await _ingredientService.GetById(uid);
            return Ok(ingredient);
        }
        return BadRequest("Invalid id");
    }
}