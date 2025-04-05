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
    
    public void Update(int idx, DeviceDTO deviceDto)
    {
        Devices[idx].Name = deviceDto.Name!;
        Devices[idx].Description = deviceDto.Description!;
        Devices[idx].DeviceStatus = deviceDto.DeviceStatus ?? DeviceStatus.Active;
    }
    
    public void RemoveAt(int idx)
    {
        Devices.RemoveAt(idx);
    }
}