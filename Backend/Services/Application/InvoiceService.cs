using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class InvoiceService: EntityFrameworkService, IRepository<InvoiceDTO>
{
    public InvoiceService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public Task<bool> Add(InvoiceDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<InvoiceDTO>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
    }

    public Task<InvoiceDTO?> GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Update(InvoiceDTO newValue)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new NotImplementedException();
    }
}