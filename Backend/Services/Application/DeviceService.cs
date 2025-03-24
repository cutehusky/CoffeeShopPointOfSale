using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class DeviceService: EntityFrameworkService, IRepository<DeviceDTO>
{
    public DeviceService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public Task<bool> Add(DeviceDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<DeviceDTO>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
    }

    public Task<DeviceDTO?> GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Update(DeviceDTO newValue)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new NotImplementedException();
    }
}