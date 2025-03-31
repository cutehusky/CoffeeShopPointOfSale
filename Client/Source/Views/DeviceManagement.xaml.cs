using System;
using System.Diagnostics;
using DTO;
using Microsoft.UI.Xaml.Controls;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using System.Threading.Tasks;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DeviceManagement : Page
    {
        public DeviceCollectionViewModel DevicesViewModel { get; set; } = new();

        public DeviceManagement()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            Load();
        }

        public async Task Load()
        {
            DevicesViewModel.Clear();
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var res = await deviceService.GetAll(0, 0);
            DevicesViewModel.Add(res);
        }

        private async void ButtonAddDialog_OnClick(object sender, RoutedEventArgs e)
        { 
            Add_DeviceName.Text = "";
            Add_DeviceDescription.Text = "";
            Add_StatusSwitch.IsOn = true;
            await AddDialog.ShowAsync();
        }

        private async void ButtonAdd_OnClick(object sender, RoutedEventArgs e)
        {
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var deviceDto = new DeviceDTO()
            {
                Name = Add_DeviceName.Text,
                Description = Add_DeviceDescription.Text,
                DeviceStatus = Add_StatusSwitch.IsOn ? DeviceStatus.Active : DeviceStatus.Inactive,
            };
            if (await deviceService.Add(deviceDto))
            {
                DevicesViewModel.Add(deviceDto);
            }
            else
            {
                // TODO: show error message
            }
            AddDialog.Hide();
        }

        private void ButtonAddDialogCancel_OnClick(object sender, RoutedEventArgs e)
        {
            AddDialog.Hide();
        }

        private void ButtonEditDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (DevicesListView.SelectedItem == null)
                return;
            var device = (DeviceViewModel)DevicesListView.SelectedItem;
            Edit_DeviceName.Text = device.Name;
            Edit_DeviceDescription.Text = device.Description;
            Edit_StatusSwitch.IsOn = device.DeviceStatus == "active";
            EditDialog.ShowAsync();
        }

        private async void ButtonDelete_OnClick(object sender, RoutedEventArgs e)
        {
            if (DevicesListView.SelectedItem == null)
                return;
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var device = (DeviceViewModel)DevicesListView.SelectedItem;
            var idx = DevicesListView.SelectedIndex;
            var deviceId = device.DeviceId;
            var res = await deviceService.DeleteById(Guid.Parse(deviceId));
            if (res)
            {
                DevicesViewModel.RemoveAt(idx);
            }
            else
            {
                // TODO: show error message
            }
        }
        
        
        private void DevicesListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid listView)
            {
                var selectedItem = listView.SelectedItem;
                if (selectedItem != null)
                {
                    EditButton.IsEnabled = true;
                    DelButton.IsEnabled = true;
                }
                else
                {
                    EditButton.IsEnabled = false;
                    DelButton.IsEnabled = false;
                }
            }
        }

        private async void ButtonEdit_OnClick(object sender, RoutedEventArgs e)
        {
            if (DevicesListView.SelectedItem == null)
                return;
            var device = (DeviceViewModel)DevicesListView.SelectedItem;
            var idx = DevicesListView.SelectedIndex;
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var deviceDto = new DeviceDTO()
            {
                DeviceId = Guid.Parse(device.DeviceId),
                Name = Edit_DeviceName.Text,
                Description = Edit_DeviceDescription.Text,
                DeviceStatus = Edit_StatusSwitch.IsOn ? DeviceStatus.Active : DeviceStatus.Inactive,
            };
            var res = await deviceService.Update(deviceDto);
            if (res)
            {
                DevicesViewModel.Update(idx, deviceDto);
            }
            else
            {
                // TODO: show error message
            }
            
            // DevicesListView.SelectedIndex = idx;
            EditDialog.Hide();
        }
        
        private void ButtonEditDialogCancel_OnClick(object sender, RoutedEventArgs e)
        {
            EditDialog.Hide();
        }
    }
    
}
