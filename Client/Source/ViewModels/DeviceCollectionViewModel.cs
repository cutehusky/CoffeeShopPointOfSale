using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class DeviceCollectionViewModel: ICollectionViewModel<DeviceDTO>
{
    public ObservableCollection<DeviceViewModel> Devices { get; set; } = new();
    
    public void Add(DeviceDTO deviceDto)
    {
        Devices.Add(DeviceViewModel.FromDTO(deviceDto));
    }

    public void Add(IEnumerable<DeviceDTO> deviceDtos)
    {
        foreach (var deviceDto in deviceDtos)
        {
            Devices.Add(DeviceViewModel.FromDTO(deviceDto));
        }
    }
    
    public void Clear()
    {
        Devices.Clear();
    }
}