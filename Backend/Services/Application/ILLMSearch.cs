using DTO;

namespace Backend.Services.Application;

public interface ILLMSearch
{
    public Task<List<OrderDTO>> SearchOrder(string prompt);
    public Task<List<ProductDTO>> SearchProduct(string prompt);

    public Task<List<IngredientDTO>> SearchIngredient(string prompt);
    public Task<List<DeviceDTO>> SearchDevice(string prompt);

    public Task<List<InvoiceDTO>> SearchInvoice(string prompt);
    public Task<List<ChartDataFloat>> BuildChartData(string prompt);
}