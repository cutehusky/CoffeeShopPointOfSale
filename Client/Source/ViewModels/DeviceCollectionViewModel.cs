using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class DeviceCollectionViewModel
{
    public ObservableCollection<DeviceViewModel> Devices { get; set; } = new();
    
    public void Add(DeviceDTO deviceDto)
    {
        Devices.Add(new DeviceViewModel()
        {
            DeviceId = deviceDto.DeviceId.ToString(),
            Name = deviceDto.Name ?? "",
            Description = deviceDto.Description ?? "",
            DeviceStatus = deviceDto.DeviceStatus == DeviceStatus.Active ? "active" : "inactive",
        });
    }
    
    public void Add(List<DeviceDTO> deviceDtos)
    {
        foreach (var deviceDto in deviceDtos)
        {
            Devices.Add(new DeviceViewModel()
            {
                DeviceId = deviceDto.DeviceId.ToString(),
                Name = deviceDto.Name ?? "",
                Description = deviceDto.Description ?? "",
                DeviceStatus = deviceDto.DeviceStatus == DeviceStatus.Active ? "active" : "inactive",
            });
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
        Devices[idx].DeviceStatus = deviceDto.DeviceStatus == DeviceStatus.Active ? "active" : "inactive";
    }
    
    public void RemoveAt(int idx)
    {
        Devices.RemoveAt(idx);
    }
}