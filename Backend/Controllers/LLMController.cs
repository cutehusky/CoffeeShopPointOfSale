using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/llmSearch")]
public class LlmController: Controller
{
    private readonly ILLMSearch _llmService;
    public LlmController(ILLMSearch llmService)
    {
        _llmService = llmService;
    }

    public class LLMSearchPrompt
    {
        public string Prompt { get; set; }
    }
    
    [HttpPost("searchOrder")]
    public async Task<IActionResult> LLMSearchOrder([FromBody] LLMSearchPrompt prompt)
    {
        try 
        {
            var response = await _llmService.SearchOrder(prompt.Prompt);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost("searchIngredient")]
    public async Task<IActionResult> LLMSearchIngredient([FromBody] LLMSearchPrompt prompt)
    {
        try 
        {
            var response = await _llmService.SearchIngredient(prompt.Prompt);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost("searchProduct")]
    public async Task<IActionResult> LLMSearchProduct([FromBody] LLMSearchPrompt prompt)
    {
        try 
        {
            var response = await _llmService.SearchProduct(prompt.Prompt);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost("searchInvoice")]
    public async Task<IActionResult> LLMSearchInvoice([FromBody] LLMSearchPrompt prompt)
    {
        try 
        {
            var response = await _llmService.SearchInvoice(prompt.Prompt);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost("searchDevice")]
    public async Task<IActionResult> LLMSearchDevice([FromBody] LLMSearchPrompt prompt)
    {
        try 
        {
            var response = await _llmService.SearchDevice(prompt.Prompt);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost("buildChart")]
    public async Task<IActionResult> LLMBuildChart([FromBody] LLMSearchPrompt prompt)
    {
        try 
        {
            var response = await _llmService.BuildChartData(prompt.Prompt);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}