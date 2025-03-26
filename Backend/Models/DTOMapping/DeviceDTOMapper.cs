using DTO;

namespace Backend.Models.DTOMapping;

public class DeviceDTOMapper: IDTOMapper<Device, DeviceDTO>
{
    private DTO.DeviceStatus ConvertTo(DeviceStatus status)
    {
        return status switch
        {
            DeviceStatus.Active => DTO.DeviceStatus.Active,
            DeviceStatus.Inactive => DTO.DeviceStatus.Inactive,
            _ => DTO.DeviceStatus.Active
        };
    }
    
    public DeviceDTO ConvertTo(Device obj)
    {
        return new DeviceDTO()
        { 
            DeviceId = obj.DeviceId, 
            Name = obj.Name, 
            DeviceStatus = ConvertTo(obj.DeviceStatus), 
            Description = obj.Description
        };
    }
    
    private DeviceStatus ConvertFrom(DTO.DeviceStatus? status)
    {
        return status switch
        {
            DTO.DeviceStatus.Active => DeviceStatus.Active,
            DTO.DeviceStatus.Inactive => DeviceStatus.Inactive,
            _ => DeviceStatus.Active
        };
    }

    public Device ConvertFrom(DeviceDTO obj)
    {
        return new Device()
        { 
            DeviceId = obj.DeviceId, 
            Name = obj.Name ?? string.Empty, 
            DeviceStatus = ConvertFrom(obj.DeviceStatus), 
            Description = obj.Description
        };
    }

    public void CopyTo(Device from, DeviceDTO to)
    {
        to.DeviceId = from.DeviceId;
        to.Name = from.Name;
        to.Description = from.Description;
        to.DeviceStatus = ConvertTo(from.DeviceStatus);
    }

    public void CopyFrom(Device from, DeviceDTO to)
    {
        from.DeviceId = to.DeviceId;
        if (to.Name != null)
            from.Name = to.Name;
        if (to.Description != null)
            from.Description = to.Description;
        if (to.DeviceStatus != null)
            from.DeviceStatus = ConvertFrom(to.DeviceStatus);
    }
}