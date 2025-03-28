using DTO;

namespace Backend.Models.DTOMapping;

public class DeviceDTOMapper: IDTOMapper<Device, DeviceDTO>
{
    public DeviceDTO ConvertTo(Device obj)
    {
        return new DeviceDTO()
        { 
            DeviceId = obj.DeviceId, 
            Name = obj.Name, 
            DeviceStatus = (DTO.DeviceStatus) obj.DeviceStatus, 
            Description = obj.Description
        };
    }

    public Device ConvertFrom(DeviceDTO obj)
    {
        return new Device()
        { 
            DeviceId = obj.DeviceId, 
            Name = obj.Name ?? string.Empty, 
            DeviceStatus = obj.DeviceStatus.HasValue ? (DeviceStatus) obj.DeviceStatus : DeviceStatus.Active, 
            Description = obj.Description
        };
    }

    public void CopyTo(Device from, DeviceDTO to)
    {
        to.DeviceId = from.DeviceId;
        to.Name = from.Name;
        to.Description = from.Description;
        to.DeviceStatus = (DTO.DeviceStatus) from.DeviceStatus;
    }

    public void CopyFrom(Device from, DeviceDTO to)
    {
        from.DeviceId = to.DeviceId;
        if (to.Name != null)
            from.Name = to.Name;
        if (to.Description != null)
            from.Description = to.Description;
        if (to.DeviceStatus != null)
            from.DeviceStatus = (DeviceStatus) to.DeviceStatus;
    }
}