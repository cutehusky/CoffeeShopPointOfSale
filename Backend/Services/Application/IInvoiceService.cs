using DTO;

namespace Backend.Services.Application;

public interface IInvoiceService: ICRUDService<InvoiceDTO>
{
    public Task<List<InvoiceDTO>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}