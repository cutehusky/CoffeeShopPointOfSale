namespace DTO;


public enum DeviceStatus
{
    Active = 0,
    Inactive = 1
}

public class DeviceDTO
{
    public Guid DeviceId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public DeviceStatus DeviceStatus { get; set; } = DeviceStatus.Active;

    public string? Description { get; set; }
}