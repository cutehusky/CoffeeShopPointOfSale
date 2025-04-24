using Backend.Models.DTOMapping;
using Mscc.GenerativeAI;
using DTO;
using Microsoft.EntityFrameworkCore;
using Model = Mscc.GenerativeAI.Model;

namespace Backend.Services.Application;

public class LLmSearch: EntityFrameworkService
{
    private readonly GoogleAI _googleAI;
    private readonly  GenerativeModel _model;
    private readonly LLMSystemInstruction _llmSystemInstruction;
    
    public LLmSearch(AppDbContext appDbContext, LLMSystemInstruction llmSystemInstruction) : base(appDbContext)
    {
        _llmSystemInstruction = llmSystemInstruction;
        _googleAI = new GoogleAI(apiKey: _llmSystemInstruction.APIKey);
        _model = _googleAI.GenerativeModel(model: Model.Gemini15Flash);
    }
    
    // TODO: load prompt from file
    
    public async Task<List<OrderDTO>> SearchOrder(string prompt)
    {
        var query = _llmSystemInstruction.PromptOrder + prompt + _llmSystemInstruction.ConstraintOrder;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var orders = await AppDbContext.Orders
            .FromSqlRaw(sql)
            .Include(o => o.AppliedVoucher)
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Product)
            .Select(o => new OrderDTOMapper().ConvertTo(o))
            .ToListAsync();
        return orders;
    }
    
    public async Task<List<ProductDTO>> SearchProduct(string prompt)
    {
        var query = _llmSystemInstruction.PromptProduct + prompt + _llmSystemInstruction.ConstraintProduct;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var products = await AppDbContext.Products
            .FromSqlRaw(sql)
            .Include(p => p.ProductIngredients)
            .ThenInclude(pi => pi.Ingredient)
            .Include(p => p.ProductDevices)
            .ThenInclude(pd => pd.Device)
            .Select(p => new ProductDTOMapper().ConvertTo(p))
            .ToListAsync();
        return products;
    }
    
    public async Task<List<IngredientDTO>> SearchIngredient(string prompt)
    {
        var query = _llmSystemInstruction.PromptIngredient + prompt + _llmSystemInstruction.ConstraintIngredient;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var ingredients = await AppDbContext.Ingredients
            .FromSqlRaw(sql)
            .Select(i => new IngredientDTOMapper().ConvertTo(i))
            .ToListAsync();
        return ingredients;
    }
    
    public async Task<List<DeviceDTO>> SearchDevice(string prompt)
    {
        var query = _llmSystemInstruction.PromptDevice + prompt + _llmSystemInstruction.ConstraintDevice;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var devices = await AppDbContext.Devices
            .FromSqlRaw(sql)
            .Select(d => new DeviceDTOMapper().ConvertTo(d))
            .ToListAsync();
        return devices;
    }
    
    public async Task<List<InvoiceDTO>> SearchInvoice(string prompt)
    {
        var query = _llmSystemInstruction.PromptInvoice + prompt + _llmSystemInstruction.ConstraintInvoice;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var invoices = await AppDbContext.Invoices
            .FromSqlRaw(sql)
            .Include(invoice => invoice.InvoiceDetail)
            .ThenInclude(detail => detail.Ingredient)
            .Select(i => new InvoiceDTOMapper().ConvertTo(i))
            .ToListAsync();
        return invoices;
    }

    public async Task<List<ChartDataFloat>> BuildChartData(string prompt)
    {
        var query = _llmSystemInstruction.PromptChart + prompt + _llmSystemInstruction.ConstraintBuildChart;
        Console.WriteLine(query);
        var response = _model.GenerateContent(query).Result;
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }

        var chartData = await AppDbContext.Set<ChartDataFloat>()
            .FromSqlRaw(sql)
            .ToListAsync();
        return chartData;
    }
}