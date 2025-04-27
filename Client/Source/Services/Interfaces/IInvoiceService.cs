using DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace CoffeeShopPointOfSale.Services.Interfaces;

public interface IInvoiceService: IRepository<InvoiceDTO>
{
    Task<Tuple<List<InvoiceDTO>, int>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}