using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Collections.Generic;
using DTO;
using System.Linq;
using System.Text.RegularExpressions;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedInvoicePage : Page
    {
        private Guid _invoiceId { get; set; }
        //private int _currentProductIndex { get; set; } = -1;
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
                    TotalPrice = (detailedInvoice.ExpenseAmount * detailedInvoice.Quantity).ToString() ?? "0"
                };
                this.Invoices.Add(productViewModel);
            }
        }

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            InvoicePriceTextBox.Text = "";
            InvoiceTextBox.Text = "";
            await AddDialog.ShowAsync();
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
                DelButton.IsEnabled = true;
            }
            else
            {
                DelButton.IsEnabled = false;
            }
        }

        private void ProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private async void ButtonAddDialog_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (!Regex.IsMatch(InvoicePriceTextBox.Text, @"^\d+$"))
            {
                InvoicePriceTextBox.Header += "* Invalid Price *";
                return;
            }

            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            var olderInvoice = await invoiceService.GetById(this._invoiceId);
            var invoiceDto = new InvoiceDTO
            {
                InvoiceId = CurrentInvoice.InvoiceId,
                Timestamp = CurrentInvoice.Timestamp,
                InvoiceDescription = CurrentInvoice.InvoiceDescription,
                ExpenseAmount = float.Parse(CurrentInvoice.ExpenseAmount ?? "0"),
                InvoiceDetail = new List<InvoiceDetailDTO>
                {
                    new InvoiceDetailDTO
                    {
                        Name = InvoiceTextBox.Text,
                        ExpenseAmount = float.Parse(InvoicePriceTextBox.Text),
                        //IngredientId = Guid.NewGuid(),
                        IngredientId = null,
                        Quantity = 1
                    }
                }
            };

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
                    TotalPrice = (newDetailedInvoice.ExpenseAmount * newDetailedInvoice.Quantity).ToString() ?? "0"
                };
                this.Invoices.Add(detailedInvoiceViewModel);
            }
            else
            {
                // Handle error
            }

            AddDialog.Hide();
        }

        private void ButtonAddDialogCancel_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            AddDialog.Hide();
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
