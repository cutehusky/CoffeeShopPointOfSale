using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.MockServices;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class ImportExportOrderManagementPage : Page
    {
        public InvoiceCollectionViewModel InvoicesViewModel { get; set; } = new();
        public ImportExportOrderManagementPage()
        {
            this.InitializeComponent();
            _ = Load();
        }

        public async Task Load()
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            (var invoices, _) = await invoiceService.GetAll(0, 0);
            InvoicesViewModel.Add(invoices);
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
            IEOrderCreatedAtTextBlock.Text = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss");
            IEOrderDescriptionTextBox.Text = "";
            await AddDialog.ShowAsync();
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

            if (res)
            {
                InvoicesViewModel.RemoveAt(idx);
            }
            else
            {
                // Handle error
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
            if (IEOrdersDataGrid.SelectedItem != null)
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

        private async void ButtonAddDialogOK_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var invoiceDto = new InvoiceDTO()
            {
                InvoiceDescription = IEOrderDescriptionTextBox.Text,
                Timestamp = DateTime.SpecifyKind(DateTime.ParseExact(IEOrderCreatedAtTextBlock.Text, "dd/MM/yyyy HH:mm:ss", null), DateTimeKind.Utc),
                ExpenseAmount = 0f
            };

            if (await invoiceService.Add(invoiceDto))
            {
                InvoicesViewModel.Add(invoiceDto);
                AddDialog.Hide();
                //Frame.Navigate(typeof(DetailedOrderPage), invoiceDto.InvoiceId);
            }
        }

        private void ButtonAddDialogCancel_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            AddDialog.Hide();
        }

        private void DetailedOrderComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
