using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedInvoicePage : Page
    {
        private Guid _invoiceId { get; set; }
        private float _tax { get; set; } = 1.1f;
        public InvoiceViewModel CurrentInvoice { get; set; } = new();
        public ObservableCollection<DetailedInvoiceViewModel> Invoices { get; } = new ObservableCollection<DetailedInvoiceViewModel>();
        public DetailedInvoicePage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is Guid invoiceId)
            {
                this._invoiceId = invoiceId;
            }

            _ = Load();
        }

        public async Task Load()
        {
            if (this._invoiceId == Guid.Empty)
            {
                return;
            }

            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var invoice = await invoiceService.GetById(this._invoiceId);
            var detailedInvoices = invoice.InvoiceDetail;

            if (invoice != null)
            {
                CurrentInvoice.InvoiceId = invoice.InvoiceId;
                CurrentInvoice.Timestamp = invoice.Timestamp ?? new DateTime();
                CurrentInvoice.InvoiceDescription = invoice.InvoiceDescription ?? "";
                CurrentInvoice.InvoicePriceBeforeTax = invoice.ExpenseAmount.ToString() ?? "0";
                CurrentInvoice.Timestamp = invoice.Timestamp ?? new DateTime();
                CurrentInvoice.TaxPrice = (invoice.ExpenseAmount * (this._tax - 1)).ToString() ?? "0";
                CurrentInvoice.ExpenseAmount = (invoice.ExpenseAmount * this._tax).ToString() ?? "0";
            }

            foreach (var detailedInvoice in detailedInvoices)
            {
                var productViewModel = new DetailedInvoiceViewModel
                {
                    No = detailedInvoice.No,
                    Name = detailedInvoice.Name ?? "",
                    ExpenseAmount = detailedInvoice.ExpenseAmount.ToString() ?? "0",
                    IngredientId = detailedInvoice.IngredientId ?? null,
                    Quantity = detailedInvoice.Quantity,
                    TotalPrice = (detailedInvoice.ExpenseAmount * detailedInvoice.Quantity  * this._tax).ToString() ?? "0"
                };
                this.Invoices.Add(productViewModel);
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
            if (InvoicesDataGrid.SelectedItem == null)
                return;

            var selectedItem = InvoicesDataGrid.SelectedItem as DetailedInvoiceViewModel;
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
            var invoiceId = this._invoiceId;

            var invoice = await invoiceService.GetById(invoiceId);

            if (invoice != null)
            {
                var updatedInvoiceDetails = invoice.InvoiceDetail.Where((_, index) => index != idx).ToList();
                invoice.InvoiceDetail = updatedInvoiceDetails;

                UpdatePriceOfInvoice(invoice);

                var res = await invoiceService.Update(invoice);

                if (res)
                {
                    Invoices.RemoveAt(idx);
                }
                else
                {
                    // Handle error
                }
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
            var olderInvoice = await invoiceService.GetById(this._invoiceId);
            var detailedInvoiceVM = (DetailedInvoiceViewModel) value;
            var invoiceDto = detailedInvoiceVM.ToDTO(CurrentInvoice);

            var allDetails = new List<InvoiceDetailDTO>();

            if (olderInvoice != null && olderInvoice.InvoiceDetail.Count > 0)
            {
                allDetails.AddRange(olderInvoice.InvoiceDetail);
            }

            allDetails.AddRange(invoiceDto.InvoiceDetail);
            invoiceDto.InvoiceDetail = allDetails;

            UpdatePriceOfInvoice(invoiceDto);

            if (await invoiceService.Update(invoiceDto))
            {
                var newDetailedInvoice = invoiceDto.InvoiceDetail.ElementAt(invoiceDto.InvoiceDetail.Count - 1);
                var detailedInvoiceViewModel = new DetailedInvoiceViewModel
                {
                    No = newDetailedInvoice.No,
                    Name = newDetailedInvoice.Name ?? "",
                    ExpenseAmount = newDetailedInvoice.ExpenseAmount.ToString() ?? "0",
                    IngredientId = newDetailedInvoice.IngredientId ?? null,
                    Quantity = newDetailedInvoice.Quantity,
                    TotalPrice = (newDetailedInvoice.ExpenseAmount * newDetailedInvoice.Quantity * this._tax).ToString() ?? "0"
                };
                this.Invoices.Add(detailedInvoiceViewModel);
            }
            else
            {
                // Handle error
            }
        }

        private async void ButtonEditDialog_OnClick(object value)
        {
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var detailedInvoiceVM = (DetailedInvoiceViewModel)value;
            var invoiceDto = detailedInvoiceVM.ToDTO(CurrentInvoice);
            var idx = InvoicesDataGrid.SelectedIndex;
            var invoiceId = this._invoiceId;
            var invoice = await invoiceService.GetById(invoiceId);
            if (invoice != null)
            {
                var updatedDetailedInvoice = invoiceDto?.InvoiceDetail?.FirstOrDefault();
                if (invoice?.InvoiceDetail != null && updatedDetailedInvoice != null)
                {
                    var list = invoice.InvoiceDetail.ToList();
                    if (idx >= 0 && idx < list.Count)
                    {
                        list[idx] = updatedDetailedInvoice;
                        invoice.InvoiceDetail.Clear();
                        foreach (var detail in list)
                            invoice.InvoiceDetail.Add(detail);
                    }
                }

                UpdatePriceOfInvoice(invoice);

                if (await invoiceService.Update(invoice))
                {
                    this.Invoices[idx].InvoiceId = CurrentInvoice.InvoiceId;
                    this.Invoices[idx].Name = detailedInvoiceVM.Name;
                    this.Invoices[idx].ExpenseAmount = detailedInvoiceVM.ExpenseAmount;
                    this.Invoices[idx].IngredientId = detailedInvoiceVM.IngredientId;
                    this.Invoices[idx].Quantity = detailedInvoiceVM.Quantity;
                    this.Invoices[idx].TotalPrice = (float.Parse(detailedInvoiceVM.ExpenseAmount) * detailedInvoiceVM.Quantity * this._tax).ToString() ?? "0";
                    this.Invoices[idx].No = detailedInvoiceVM.No;
                }
                else
                {
                    // Handle error
                }
            }
        }

        private void UpdatePriceOfInvoice(InvoiceDTO invoiceDto)
        {
            var originalPrice = invoiceDto.InvoiceDetail.Sum(p => p.ExpenseAmount * p.Quantity);
            invoiceDto.ExpenseAmount = originalPrice * this._tax;

            CurrentInvoice.InvoicePriceBeforeTax = originalPrice.ToString();
            CurrentInvoice.TaxPrice = (originalPrice * (this._tax - 1)).ToString() ?? "0";
            CurrentInvoice.ExpenseAmount = invoiceDto.ExpenseAmount.ToString();
        }
    }
}
