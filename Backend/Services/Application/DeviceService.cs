using Backend.Models.DTOMapping;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class DeviceService: EntityFrameworkService, IRepository<DeviceDTO>
{
    public DeviceService(AppDbContext appDbContext) : base(appDbContext)
    {
    }
    
    public async Task<bool> Add(DeviceDTO value)
    {
        try
        {
            await AppDbContext.Devices.AddAsync(
                new DeviceDTOMapper().ConvertFrom(value));
            var rowAffected = await AppDbContext.SaveChangesAsync();
            return rowAffected != 0;
        }
        catch (Exception e)
        {
            // Console.WriteLine(e);
            return false;
        }
    }

    public async Task<List<DeviceDTO>> GetAll(int offset, int limit, int filter)
    {
        if (offset < 0)
            offset = 0;
        var query = AppDbContext.Devices.AsNoTracking();
        var deviceStatusFilter = (DeviceStatusFilter)filter;
        query = deviceStatusFilter switch
        {
            DeviceStatusFilter.Active => query.Where(device => device.DeviceStatus == Models.DeviceStatus.Active),
            DeviceStatusFilter.Inactive => query.Where(device => device.DeviceStatus == Models.DeviceStatus.Inactive),
            _ => query
        };
        
        var selectQuery = query
            .OrderByDescending(device => device.UpdatedAt)
            .Select(device => new DeviceDTOMapper().ConvertTo(device));

        if (limit <= 0)
            return await selectQuery.ToListAsync();
        return await selectQuery.Skip(offset).Take(limit).ToListAsync();
    }

    public async Task<DeviceDTO?> GetById(Guid id)
    {
        return await AppDbContext.Devices
            .Where(device => device.DeviceId == id)
            .Select(device =>
            new DeviceDTOMapper().ConvertTo(device)).AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task<bool> Update(DeviceDTO newValue)
    {
        var target = await AppDbContext.Devices
            .Where(device => newValue.DeviceId == device.DeviceId)
            .FirstOrDefaultAsync();
        if (target == null)
        {
            return false;
        }

        new DeviceDTOMapper().CopyFrom(target, newValue);
        var rowAffect = await AppDbContext.SaveChangesAsync();
        return rowAffect != 0;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.Devices
            .Where(v => v.DeviceId == id)
            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }

    public Task<int> Count(int filter)
    {
        var query = AppDbContext.Devices.AsNoTracking();
        var deviceStatusFilter = (DeviceStatusFilter)filter;
        query = deviceStatusFilter switch
        {
            DeviceStatusFilter.Active => query.Where(device => device.DeviceStatus == Models.DeviceStatus.Active),
            DeviceStatusFilter.Inactive => query.Where(device => device.DeviceStatus == Models.DeviceStatus.Inactive),
            _ => query
        };
        return query.CountAsync();
    }
}