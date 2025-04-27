using System.ComponentModel.DataAnnotations;

namespace Backend.Models;


public enum DeviceStatus
{
    Active = 0,
    Inactive = 1
}

public class Device: ITimestampedEntity
{
    [Key]
    public Guid DeviceId { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "";
    public DeviceStatus DeviceStatus { get; set; } = DeviceStatus.Active;

    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}