using System;
using System.Collections.ObjectModel;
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


namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DeviceManagement : Page, IPaginationPage
    {
        // TODO: Add Pagination and filtering
        public DeviceCollectionViewModel DevicesViewModel { get; set; } = new();

        public DeviceManagement()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            PagingBar.PagingInfo.PageSize = 20;
        }

        private async Task Load(int offset , int limit)
        {
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var res = await deviceService.GetAll(offset, limit);
            DevicesViewModel.Clear();
            DevicesViewModel.Add(res.Item1);
            PagingBar.PagingInfo.TotalItems = res.Item2;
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

        public int GetPageNumber()
        {
            return  PagingBar.PagingInfo.CurrentPage;
        }

        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            return Load((PagingBar.PagingInfo.CurrentPage - 1) * 
                       PagingBar.PagingInfo.PageSize, PagingBar.PagingInfo.PageSize);
        }
    }
}
