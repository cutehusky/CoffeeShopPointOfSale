using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedInvoicePage : Page
    {
        public InvoiceViewModel CurrentInvoice { get; private set; } = new();
        public DetailedInvoicePage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is InvoiceViewModel invoiceViewModel)
            {
                CurrentInvoice = invoiceViewModel;
            } 
        }

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var dialog = new DetailedInvoiceDialog
            {
                Title = "Thêm hóa đơn chi tiêu/ nhập hàng",
                XamlRoot = this.XamlRoot,
                DetailedInvoiceViewModel = new DetailedInvoiceViewModel(),
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Thêm"
            };

            dialog.ButtonOkClick += ButtonAddDialog_OnClick;
            await dialog.ShowAsync();
        }

        private async void EditButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (InvoicesDataGrid.SelectedItem is not DetailedInvoiceViewModel selectedItem)
                return;

            var dialog = new DetailedInvoiceDialog
            {
                Title = "Sửa hóa đơn chi tiêu/ nhập hàng",
                XamlRoot = this.XamlRoot,
                DetailedInvoiceViewModel = selectedItem,
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Cập nhật"
            };

            dialog.ButtonOkClick += ButtonEditDialog_OnClick;
            await dialog.ShowAsync();
        }

        private async void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (InvoicesDataGrid.SelectedItem == null)
                return;

            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var idx = InvoicesDataGrid.SelectedIndex;
            CurrentInvoice.Invoices.RemoveAt(idx);
            var invoiceDto = CurrentInvoice.ToDTO();
            var res = await invoiceService.Update(invoiceDto);
            if (res)
            {
            }
            else
            {
                // Handle error
            }
        }

        private void OrderDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InvoicesDataGrid.SelectedItem != null)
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

        private void ProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private async void ButtonAddDialog_OnClick(object value)
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var detailedInvoiceVm = (DetailedInvoiceViewModel) value;
            CurrentInvoice.Invoices.Add(detailedInvoiceVm);
            var invoiceDto = CurrentInvoice.ToDTO();
            if (await invoiceService.Update(invoiceDto))
            {
                
            }
            else
            {
                // Handle error
            }
        }

        private async void ButtonEditDialog_OnClick(object value)
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var invoiceDto = CurrentInvoice.ToDTO();
            if (await invoiceService.Update(invoiceDto))
            {
                
            }
            else
            {
                // Handle error
            }
        }
    }
}
