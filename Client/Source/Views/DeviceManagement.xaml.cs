using System;
using Microsoft.UI.Xaml.Controls;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Views.Components;
using CommunityToolkit.WinUI.UI.Controls;
using DTO;
using Microsoft.UI.Xaml;


namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DeviceManagement : Page, IPaginationPage
    {
        public DeviceCollectionViewModel DevicesViewModel { get; set; } = new();

        /// <summary>
        /// -2: No item selected
        /// -1: Last item selected
        /// 0: First item selected
        /// ...
        /// </summary>
        private int _lastSelectedIndex = -2;

        public DeviceManagement()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 5;
        }

        private async Task Load(int offset , int limit)
        {
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var res = await deviceService.GetAll(offset, limit, (int) _filter);
            DevicesViewModel.Clear();
            DevicesViewModel.Add(res.Item1);
            PagingBar.PagingInfo.TotalItems = res.Item2;
            if (_lastSelectedIndex < -1)
                return;
            if (_lastSelectedIndex == -1)
                DevicesListView.SelectedIndex = DevicesViewModel.Devices.Count - 1;
            else if (_lastSelectedIndex < DevicesViewModel.Devices.Count)
                DevicesListView.SelectedIndex = _lastSelectedIndex;
            else
                DevicesListView.SelectedIndex = DevicesViewModel.Devices.Count - 1;
            _lastSelectedIndex = -2;
        }

        private async void ButtonAddDialog_OnClick(object sender, RoutedEventArgs e)
        { 
            var dialog = new DeviceDialog
            {
                Title = "Thêm thiết bị",
                XamlRoot = this.XamlRoot,
                Device = new DeviceViewModel(),
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Thêm"
            };
            dialog.ButtonOkClick += ButtonAdd_OnClick;
            await dialog.ShowAsync();
        }

        private async void ButtonAdd_OnClick(object value)
        {
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var deviceViewModel = (DeviceViewModel) value;
            var deviceDto = deviceViewModel.ToDTO();
            if (!await deviceService.Add(deviceDto))
            {
                ShowError("Thêm thiết bị thất bại");
            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
        }
        
        private async void ButtonDelete_OnClick(object sender, RoutedEventArgs e)
        {
            if (DevicesListView.SelectedItem == null)
                return;
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var device = (DeviceViewModel)DevicesListView.SelectedItem;
            var deviceId = device.DeviceId;
            var res = await deviceService.DeleteById(deviceId);
            if (!res)
            {
                ShowError("Xóa thiết bị thất bại");
                _lastSelectedIndex = DevicesListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                if (DevicesListView.SelectedIndex == 0
                    && PagingBar.PagingInfo.CurrentPage > 1)
                    _lastSelectedIndex = -1;
                else
                    _lastSelectedIndex = DevicesListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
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
        
        private async void ButtonEditDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (DevicesListView.SelectedItem == null)
                return;
            var device = (DeviceViewModel)DevicesListView.SelectedItem;
            
            var dialog = new DeviceDialog
            {
                Title = "Thêm thiết bị",
                XamlRoot = XamlRoot,
                Device = device,
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Cập nhật"
            };
            dialog.ButtonOkClick += ButtonEdit_OnClick;
            await dialog.ShowAsync();
        }

        private async void ButtonEdit_OnClick(object value)
        {
            if (DevicesListView.SelectedItem == null)
                return;
            var deviceViewModel = (DeviceViewModel)value;
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            var deviceDto = deviceViewModel.ToDTO();
            var res = await deviceService.Update(deviceDto);
            if (!res)
            {
                ShowError("Cập nhật thiết bị thất bại");
                _lastSelectedIndex = DevicesListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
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

        private DeviceStatusFilter _filter;
        private void DeviceFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                _filter = (DeviceStatusFilter) comboBox.SelectedIndex;
                PagingBar?.PagingInfo?.ForceSetPage(1);
            }
        }
        
        private void ShowError(string message)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                var dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Lỗi",
                    Content = message,
                    CloseButtonText = "OK"
                };
                dialog.ShowAsync();
            });
        }
    }
}
