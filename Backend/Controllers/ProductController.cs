using Backend.Models.DTOs;
using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : Controller
{
    private readonly ILogger<ProductController> _logger;
    private readonly ProductService _productService;

    public ProductController(ILogger<ProductController> logger, ProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] ProductDTO product)
    {
        var createdProduct = await _productService.Add(product);
        return Ok(new ActionResponse<bool> { Result = createdProduct });
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll([FromQuery] int limit, [FromQuery] int offset)
    {
        var products = await _productService.GetAll(offset, limit);
        return Ok(new GetAllResponse<ProductDTO>
        {
            Result = products,
            Total = await _productService.Count()
        });
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (Guid.TryParse(id, out var uid))
        {
            var product = await _productService.GetById(uid);
            return Ok(product);
        }
        return BadRequest("Invalid product ID");
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] ProductDTO product)
    {
        var updatedProduct = await _productService.Update(product);
        return Ok(new ActionResponse<bool> { Result = updatedProduct });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var res = await _productService.DeleteById(uid);
            return Ok(new ActionResponse<bool> { Result = res });
        }
        return BadRequest("Invalid product ID");
    }
    
    [HttpPost("[action]")]
    public async Task<IActionResult> AddImage([FromForm] FileUpload request)
    {
        var res = await _productService.AddImage(request);
        return Ok(new ActionResponse<bool> { Result = res });
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetImage([FromQuery] string filePath)
    {
        var decodedPath = Uri.UnescapeDataString(filePath);
        var res = await _productService.GetImage(decodedPath);
        if (res == null)
            return NotFound();
        return File(res, "application/octet-stream", Path.GetFileName(decodedPath));
    }
}
