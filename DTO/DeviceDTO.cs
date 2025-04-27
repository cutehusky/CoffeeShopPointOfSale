namespace DTO;


public enum DeviceStatus
{
    Active = 0,
    Inactive = 1
}

public enum DeviceStatusFilter
{
    All = 0,
    Active = 1,
    Inactive = 2
}

public class DeviceDTO
{
    public Guid DeviceId { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public DeviceStatus? DeviceStatus { get; set; }

    public string? Description { get; set; }
}