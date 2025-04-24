using System.Collections.Generic;
using System.Threading.Tasks;
using DTO;

namespace CoffeeShopPointOfSale.Services.Interfaces
{
    public interface ILLMService
    {
        Task<List<OrderDTO>> GetLLMSearchOrder(string prompt);
        Task<List<IngredientDTO>> GetLLMSearchIngredient(string prompt);
        Task<List<ProductDTO>> GetLLMSearchProduct(string prompt);
        Task<List<InvoiceDTO>> GetLLMSearchInvoice(string prompt);
        Task<List<DeviceDTO>> GetLLMSearchDevice(string prompt);
        Task<List<ChartDataFloat>> GetLLMSearchChart(string prompt);
    }
}
