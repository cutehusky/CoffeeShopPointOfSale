using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using CommunityToolkit.WinUI.UI.Controls;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class ImportExportOrderManagementPage : Page, IPaginationPage
    {
        private int _lastSelectedIndex = -2;
        public InvoiceCollectionViewModel InvoicesViewModel { get; set; } = new();
        public ImportExportOrderManagementPage()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 10;
        }

        public async Task Load(int offset, int limit)
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            (var invoices, var count) = await invoiceService.GetAll(offset, limit);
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
        private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedStatus = (OrderFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "1 month";

            if (selectedStatus != "1 month")
            {

            }
        }

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var dialog = new IEOrderDialog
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
            var idx = IEOrdersDataGrid.SelectedIndex;
            var invoiceId = invoice.InvoiceId;
            var res = await invoiceService.DeleteById(invoiceId);

            if (!res)
            {
                _lastSelectedIndex = IEOrdersDataGrid.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                if (IEOrdersDataGrid.SelectedIndex == 0)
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
                Frame.Navigate(typeof(DetailedInvoicePage), invoice.InvoiceId);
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
            var invoiceVM = (InvoiceViewModel)value;
            var invoiceDto = invoiceVM.ToDTO();

            //var invoiceDto = new InvoiceDTO()
            //{
            //    InvoiceDescription = IEOrderDescriptionTextBox.Text,
            //    Timestamp = DateTime.SpecifyKind(DateTime.ParseExact(IEOrderCreatedAtTextBlock.Text, "dd/MM/yyyy HH:mm:ss", null), DateTimeKind.Utc),
            //    ExpenseAmount = 0f
            //};

            if (!await invoiceService.Add(invoiceDto))
            {

            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
        }

        private void DetailedOrderComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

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

    }
}
