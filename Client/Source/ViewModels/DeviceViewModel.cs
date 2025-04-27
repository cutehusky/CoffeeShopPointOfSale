using System;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class DeviceViewModel: ViewModelBase
{
    private Guid _deviceId = Guid.NewGuid();
    private string _name = "";
    private DeviceStatus _deviceStatus = DeviceStatus.Active;
    private string _description = "";

    public Guid DeviceId
    {
        get => _deviceId;
        set => SetProperty(ref _deviceId, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public DeviceStatus DeviceStatus
    {
        get => _deviceStatus;
        set => SetProperty(ref _deviceStatus, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public static DeviceViewModel FromDTO(DeviceDTO deviceDto)
    {
        return new DeviceViewModel()
        {
            DeviceId = deviceDto.DeviceId,
            Name = deviceDto.Name ?? "",
            Description = deviceDto.Description ?? "",
            DeviceStatus = deviceDto.DeviceStatus ?? DeviceStatus.Active,
        };
    }

    public DeviceDTO ToDTO()
    {
        return new DeviceDTO()
        {
            DeviceId = DeviceId,
            Name = Name,
            Description = Description,
            DeviceStatus = DeviceStatus
        };
    }
}