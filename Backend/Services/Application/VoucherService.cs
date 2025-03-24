using Backend.Models.DTOMapping;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class VoucherService: EntityFrameworkService, IRepository<VoucherDTO>
{
    public VoucherService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public Task<bool> Add(VoucherDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<VoucherDTO>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
    }

    public Task<VoucherDTO?> GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Update(VoucherDTO newValue)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new NotImplementedException();
    }
}