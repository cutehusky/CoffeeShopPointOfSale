using System;
using System.Diagnostics;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using CommunityToolkit.WinUI.UI.Controls;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class VoucherManagement : Page, IPaginationPage
    {
        public VoucherCollectionViewModel VouchersViewModel { get; set; } = new();
        /// <summary>
        /// -2: No item selected
        /// -1: Last item selected
        /// 0: First item selected
        /// ...
        /// </summary>
        private int _lastSelectedIndex = -2;
        
        public VoucherManagement()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 3;
        }

        
        private async Task Load(int offset, int limit)
        {
            var voucherService = ServicesProvider.GetService<IVoucherService>()!;
            var res = await voucherService.GetAll(offset, limit, (int) _filter);
            VouchersViewModel.Clear();
            VouchersViewModel.Add(res.Item1);
            PagingBar.PagingInfo.TotalItems = res.Item2;
              
            if (_lastSelectedIndex < -1)
                return;
            if (_lastSelectedIndex == -1)
                VoucherListView.SelectedIndex = VouchersViewModel.Vouchers.Count - 1;
            else if (_lastSelectedIndex < VouchersViewModel.Vouchers.Count)
                VoucherListView.SelectedIndex = _lastSelectedIndex;
            else
                VoucherListView.SelectedIndex = VouchersViewModel.Vouchers.Count - 1;
            //Debug.WriteLine(PromotionListView.SelectedIndex);
            _lastSelectedIndex = -2;
        }
        
        private async void ButtonAddDialog_OnClick(object sender, RoutedEventArgs e)
        {
            var voucherDialog = new VoucherDialog
            {
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Đóng",
                Title = "Thêm mã giảm giá",
                Voucher = new VoucherViewModel(),
                XamlRoot = XamlRoot
            };
            voucherDialog.ButtonOkClick += ButtonAdd_OnClick;
            await voucherDialog.ShowAsync();
        }
        
        private async void ButtonAdd_OnClick(object value)
        {
            var voucher = (VoucherViewModel) value;
            var voucherService = ServicesProvider.GetService<IVoucherService>()!;
            var voucherDto = voucher.ToDTO();
            
            if ((bool)voucherDto.IsUnlimited!)
                voucherDto.MaxUseCount = 0;
            else
                voucherDto.MaxUseCount = voucherDto.MaxUseCount < voucher.UsedCount
                    ? voucher.UsedCount
                    : voucherDto.MaxUseCount;
            
            var res = await voucherService.Add(voucherDto);
            if (!res)
            {
                ShowError("Thêm mã giảm giá thất bại");
            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
        }

        private async void ButtonEditDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (VoucherListView.SelectedItem == null)
                return;
            var voucher = (VoucherViewModel) VoucherListView.SelectedItem;
            var voucherDialog = new VoucherDialog
            {
                CustomPrimaryButtonText = "Cập nhật",
                CustomCloseButtonText = "Đóng",
                Title = "Cập nhật mã giảm giá",
                Voucher = voucher,
                XamlRoot = XamlRoot
            };
            voucherDialog.ButtonOkClick += ButtonEdit_OnClick;
            await voucherDialog.ShowAsync();
        }

        private async void ButtonEdit_OnClick(object value)
        {
            var voucherService = ServicesProvider.GetService<IVoucherService>()!;
            var voucherViewModel = (VoucherViewModel) value;
            var voucherDto = voucherViewModel.ToDTO();
            var res = await voucherService.Update(voucherDto);
            Debug.WriteLine(voucherDto);
            if (!res)
            {
                ShowError("Cập nhật mã giảm giá thất bại");
                _lastSelectedIndex = VoucherListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
        }

        private async void ButtonDelete_OnClick(object sender, RoutedEventArgs e)
        {
            if (VoucherListView.SelectedItem == null)
                return;
            var voucherService = ServicesProvider.GetService<IVoucherService>()!;
            var voucher = (VoucherViewModel) VoucherListView.SelectedItem;
            var voucherId = voucher.VoucherId;
            var res = await voucherService.DeleteById(voucherId);
            if (!res)
            {
                ShowError("Xóa mã giảm giá thất bại");
                _lastSelectedIndex = VoucherListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                if (VoucherListView.SelectedIndex == 0
                    && PagingBar.PagingInfo.CurrentPage > 1)
                    _lastSelectedIndex = -1;
                else
                    _lastSelectedIndex = VoucherListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
        }

        private void VoucherListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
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

        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            return Load(offset, limit);
        }

        public int GetPageNumber()
        {
            return PagingBar.PagingInfo.CurrentPage;
        }

        private VoucherStatusFilter _filter = VoucherStatusFilter.All;
        private void VoucherFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                _filter = (VoucherStatusFilter) comboBox.SelectedIndex;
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
