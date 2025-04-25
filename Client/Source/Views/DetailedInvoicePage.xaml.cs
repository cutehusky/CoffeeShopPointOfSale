using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedInvoicePage : Page
    {
        public InvoiceViewModel CurrentInvoice { get; private set; } = new();
        public static ObservableCollection<IngredientDTO> AvailableIngredients { get; } = new();
        public DetailedInvoicePage()
        {
            this.InitializeComponent();
        }

        protected override async void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is InvoiceViewModel invoiceViewModel)
            {
                CurrentInvoice = invoiceViewModel;
                await LoadDetailedInvoiceIngredients();
            } 
        }

        private async Task LoadDetailedInvoiceIngredients()
        {
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var res = await ingredientService.GetAll(0, 0, 0);
            AvailableIngredients.Clear();
            foreach (var ingredientDto in res.Item1)
            {
                AvailableIngredients.Add(ingredientDto);
            }
        }

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var dialog = new DetailedInvoiceDialog
            {
                Title = "Thêm hóa đơn chi tiêu/ nhập hàng",
                XamlRoot = this.XamlRoot,
                DetailedInvoiceViewModel = new DetailedInvoiceViewModel(),
                AvailableIngredients = AvailableIngredients,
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
                AvailableIngredients = AvailableIngredients,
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
                ShowError("Lỗi khi xóa hóa đơn chi tiêu/ nhập hàng");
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
                ShowError("Lỗi khi thêm hóa đơn chi tiêu/ nhập hàng");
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
                ShowError("Lỗi khi sửa hóa đơn chi tiêu/ nhập hàng");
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
