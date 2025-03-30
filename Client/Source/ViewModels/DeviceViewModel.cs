using System;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class DeviceViewModel: ViewModelBase
{
    private string _deviceId;
    private string _name;
    private string _deviceStatus; // TODO: Change to enum and use converter in ui
    private string _description;

    public string DeviceId
    {
        get => _deviceId;
        set => SetProperty(ref _deviceId, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string DeviceStatus
    {
        get => _deviceStatus;
        set => SetProperty(ref _deviceStatus, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }
}