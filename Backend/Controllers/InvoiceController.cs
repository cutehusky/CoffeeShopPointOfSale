using Backend.Services.Application;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoiceController : Controller
{
    private readonly ILogger<InvoiceController> _logger;
    private IInvoiceService _invoiceService;

    public InvoiceController(ILogger<InvoiceController> logger,
        IInvoiceService invoiceService)
    {
        _logger = logger;
        _invoiceService = invoiceService;
    }


    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll([FromQuery] int limit, [FromQuery] int offset)
    {
        var invoices = await _invoiceService.GetAll(offset, limit, 0);
        return Ok(new GetAllResponse<InvoiceDTO>
        {
            Result = invoices,
            Total = await _invoiceService.Count(0)
        });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Add([FromBody] InvoiceDTO data)
    {
        var createInvoice = await _invoiceService.Add(data);
        return Ok(new ActionResponse<bool>() { Result = createInvoice });
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Update([FromBody] InvoiceDTO data)
    {
        var invoice = await _invoiceService.Update(data);
        return Ok(new ActionResponse<bool>() { Result = invoice });
    }


    [HttpPost("[action]")]
    public async Task<IActionResult> DeleteById([FromBody] IdRequest request)
    {
        if (Guid.TryParse(request.Id, out var uid))
        {
            var res = await _invoiceService.DeleteById(uid);
            return Ok(new ActionResponse<bool>() { Result = res });
        }
        return BadRequest("Invalid id");
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (Guid.TryParse(id, out var uid))
        {
            var invoice = await _invoiceService.GetById(uid);
            return Ok(invoice);
        }
        return BadRequest("Invalid id");
    }

    [HttpGet("by-date-range")]
    public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        DateTime start = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
        DateTime end = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);

        var invoices = await _invoiceService.GetByDateRangeAsync(start, end);
        return Ok(new GetAllResponse<InvoiceDTO>
        {
            Result = invoices,
            //Total = await _invoiceService.Count(0)
        });
    }
}