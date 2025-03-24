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
    private AppDbContext _dbContext;

    public TestController(ILogger<TestController> logger, AppDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetTest()
    {
        var products = await _dbContext.Products.Select(product => new ProductDTO()
        {
            Name = product.Name,
            Category = product.Category,
            ProductId = product.ProductId,
            Price = product.Price
        }).ToListAsync();

        return Ok(products);
    }
}