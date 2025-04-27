using System.Diagnostics;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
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
    public sealed partial class SalesPromotionManagement : Page, IPaginationPage
    {

        public SalesPromotionCollectionViewModel SalesPromotionsViewModel { get; set; } = new();
        /// <summary>
        /// -2: No item selected
        /// -1: Last item selected
        /// 0: First item selected
        /// ...
        /// </summary>
        private int _lastSelectedIndex = -2;

        private async Task Load(int offset, int limit)
        {
            var salesPromotionService = ServicesProvider.GetService<ISalesPromotionService>()!;
            var res = await salesPromotionService.GetAll(offset, limit, (int) _filter);
            SalesPromotionsViewModel.Clear();
            SalesPromotionsViewModel.Add(res.Item1);
            PagingBar.PagingInfo.TotalItems = res.Item2;
            //Debug.WriteLine(_lastSelectedIndex);

            if (_lastSelectedIndex < -1)
                return;
            if (_lastSelectedIndex == -1)
                PromotionListView.SelectedIndex = SalesPromotionsViewModel.SalesPromotions.Count - 1;
            else if (_lastSelectedIndex < SalesPromotionsViewModel.SalesPromotions.Count)
                PromotionListView.SelectedIndex = _lastSelectedIndex;
            else
                PromotionListView.SelectedIndex = SalesPromotionsViewModel.SalesPromotions.Count - 1;
            //Debug.WriteLine(PromotionListView.SelectedIndex);
            _lastSelectedIndex = -2;
        }

        public SalesPromotionManagement()
        {
            this.InitializeComponent();
            Debug.WriteLine("SalesPromotionManagement");
            PagingBar.PagingInfo.PageSize = 3;
        }

        private void ButtonAddDialog_OnClick(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(SalesPromotionFormPage), new FormContent()
            {
                ButtonOkClick = ButtonAdd_OnClick,
                ButtonCancelClick = (value) => { Frame.Navigate(GetType()); },
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Hủy",
                Title = "Thêm khuyến mãi",
                FormValue = new SalesPromotionViewModel()
            });
        }

        private async void ButtonAdd_OnClick(object value)
        {
            var salesPromotionService = ServicesProvider.GetService<ISalesPromotionService>()!;
            var salesPromotion = (SalesPromotionViewModel)value;
            var salesPromotionDto = salesPromotion.ToDTO();
            var res = await salesPromotionService.Add(salesPromotionDto);
            Debug.WriteLine(salesPromotionDto);
            if (!res)
            {
                ShowError("Thêm khuyến mãi thất bại");
                //_lastSelectedIndex = PromotionListView.SelectedIndex;
                //PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                //_lastSelectedIndex = 0;
                //PagingBar.PagingInfo.ForceSetPage(1);
            }
            Frame.Navigate(GetType());
        }

        private void ButtonEditDialog_OnClick(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(SalesPromotionFormPage), new FormContent()
            {
                CustomPrimaryButtonText = "Lưu",
                CustomCloseButtonText = "Hủy",
                Title = "Chỉnh sửa khuyến mãi",
                FormValue = (SalesPromotionViewModel)PromotionListView.SelectedItem,
                ButtonOkClick = ButtonEdit_OnClick,
                ButtonCancelClick = (value) => { Frame.Navigate(GetType()); }
            });
        }

        private async void ButtonEdit_OnClick(object value)
        {
            var salesPromotionService = ServicesProvider.GetService<ISalesPromotionService>()!;
            var salesPromotion = (SalesPromotionViewModel)value;
            var salesPromotionDto = salesPromotion.ToDTO();

            if (salesPromotionDto.PromotionType == PromotionType.MinCount)
            {
                salesPromotionDto.ProductRequired?.Clear();
            }
            else
            {
                salesPromotionDto.MinOrderAmount = 0;
            }

            var res = await salesPromotionService.Update(salesPromotionDto);
            Debug.WriteLine(salesPromotionDto);
            if (!res)
            {
                ShowError("Cập nhật khuyến mãi thất bại");
                //_lastSelectedIndex = PromotionListView.SelectedIndex;
                //PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                //_lastSelectedIndex = 0;
                //PagingBar.PagingInfo.ForceSetPage(1);
            }
            Frame.Navigate(GetType());
        }

        private async void ButtonDelete_OnClick(object sender, RoutedEventArgs e)
        {
            if (PromotionListView.SelectedItem == null)
                return;
            var salesPromotionService = ServicesProvider.GetService<ISalesPromotionService>()!;
            var salesProm = (SalesPromotionViewModel)PromotionListView.SelectedItem;
            var promoId = salesProm.PromoId;
            var res = await salesPromotionService.DeleteById(promoId);
            if (!res)
            {
                ShowError("Xóa khuyến mãi thất bại");
                _lastSelectedIndex = PromotionListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                if (PromotionListView.SelectedIndex == 0
                    && PagingBar.PagingInfo.CurrentPage > 1)
                    _lastSelectedIndex = -1;
                else
                    _lastSelectedIndex = PromotionListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
        }

        private void SalesPromotionListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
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

        private PromotionStatusFilter _filter = PromotionStatusFilter.All;
        private void PromotionFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                _filter = (PromotionStatusFilter) comboBox.SelectedIndex;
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
