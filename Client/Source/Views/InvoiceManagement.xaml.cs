using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class InvoiceManagement : Page, IPaginationPage
    {
        private int _lastSelectedIndex = -2;
        public InvoiceCollectionViewModel InvoicesViewModel { get; set; } = new();
        public InvoiceManagement()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 5;
        }

        public async Task Load(int offset, int limit)
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var (invoices, count) = await invoiceService.GetAll(offset, limit, 0);
            InvoicesViewModel.Clear();
            InvoicesViewModel.Add(invoices);
            PagingBar.PagingInfo.TotalItems = count;
            if (_lastSelectedIndex < -1)
                return;
            if (_lastSelectedIndex == -1)
                IEOrdersDataGrid.SelectedIndex = InvoicesViewModel.Invoices.Count - 1;
            else if (_lastSelectedIndex < InvoicesViewModel.Invoices.Count)
                IEOrdersDataGrid.SelectedIndex = _lastSelectedIndex;
            else
                IEOrdersDataGrid.SelectedIndex = InvoicesViewModel.Invoices.Count - 1;
        }

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var dialog = new InvoiceDialog
            {
                Title = "Thêm đơn hàng",
                XamlRoot = this.XamlRoot,
                Order = new InvoiceViewModel(),
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Hủy",
            };

            dialog.ButtonOkClick += ButtonAddDialog_OnClick;
            await dialog.ShowAsync();
        }

        private async void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (IEOrdersDataGrid.SelectedItem == null)
                return;
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var invoice = (InvoiceViewModel) IEOrdersDataGrid.SelectedItem;
            var invoiceId = invoice.InvoiceId;
            var res = await invoiceService.DeleteById(invoiceId);

            if (!res)
            {
                _lastSelectedIndex = IEOrdersDataGrid.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                if (IEOrdersDataGrid.SelectedIndex == 0
                    && PagingBar.PagingInfo.CurrentPage > 1)
                    _lastSelectedIndex = -1;
                else
                    _lastSelectedIndex = IEOrdersDataGrid.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
        }

        private void ViewDetailButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (IEOrdersDataGrid.SelectedItem is InvoiceViewModel invoice)
            {
                Frame.Navigate(typeof(DetailedInvoicePage), invoice);
            }
        }

        private void OrderDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid dataGrid)
            {
                var selectedItem = dataGrid.SelectedItem;
                if (selectedItem != null)
                {
                    DelButton.IsEnabled = true;
                    ViewDetailButton.IsEnabled = true;
                }
                else
                {
                    DelButton.IsEnabled = false;
                    ViewDetailButton.IsEnabled = false;
                }
            }
        }

        private async void ButtonAddDialog_OnClick(object value)
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var invoiceVm = (InvoiceViewModel)value;
            var invoiceDto = invoiceVm.ToDTO();

            if (!await invoiceService.Add(invoiceDto))
            {
                ShowError("Thêm hóa đơn chi tiêu/ nhập hàng thất bại");
            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
        }

        public int GetPageNumber()
        {
            return PagingBar.PagingInfo.CurrentPage;
        }

        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            return Load((PagingBar.PagingInfo.CurrentPage - 1) *
                       PagingBar.PagingInfo.PageSize, PagingBar.PagingInfo.PageSize);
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
