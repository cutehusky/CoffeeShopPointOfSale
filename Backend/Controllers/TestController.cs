using System.Diagnostics;
using Backend.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : Controller
{
    private readonly ILogger<TestController> _logger;
    private AppDbContext _appDbContext;

    public TestController(ILogger<TestController> logger, AppDbContext appDbContext)
    {
        _logger = logger;
        _appDbContext = appDbContext;
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetTest()
    {
        var products = await _appDbContext.Products.Select(product => new ProductDTO()
        {
            Name = product.Name,
            Category = product.Category,
            ProductId = product.ProductId,
            Price = product.Price
        }).ToListAsync();

        return Ok(products);
    }
}