using DTO;
using System;
using System.Collections.Generic;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class InvoiceViewModel : ViewModelBase
    {
        private Guid _invoiceId;
        private string? _invoiceDescription;
        private string? _expenseAmount = "0";
        private DateTime? _timestamp;
        private string? _invoicePriceBeforeTax = "0";
        private string? _taxPrice = "0";

        public Guid InvoiceId
        {
            get => _invoiceId;
            set => SetProperty(ref _invoiceId, value);
        }
        public string? InvoiceDescription
        {
            get => _invoiceDescription;
            set => SetProperty(ref _invoiceDescription, value);
        }
        public string? ExpenseAmount
        {
            get => _expenseAmount;
            set => SetProperty(ref _expenseAmount, value);
        }
        public DateTime? Timestamp
        {
            get => _timestamp;
            set => SetProperty(ref _timestamp, value);
        }
        public string? InvoicePriceBeforeTax
        {
            get => _invoicePriceBeforeTax;
            set => SetProperty(ref _invoicePriceBeforeTax, value);
        }
        public string? TaxPrice
        {
            get => _taxPrice;
            set => SetProperty(ref _taxPrice, value);
        }
        public static InvoiceViewModel FromDTO(InvoiceDTO invoiceDto)
        {
            return new InvoiceViewModel()
            {
                InvoiceId = invoiceDto.InvoiceId,
                ExpenseAmount = invoiceDto.ExpenseAmount.ToString(),
                InvoiceDescription = invoiceDto.InvoiceDescription,
                Timestamp = invoiceDto.Timestamp,
                InvoicePriceBeforeTax = "0",
                TaxPrice = "0",
            };
        }
        public InvoiceDTO ToDTO()
        {
            return new InvoiceDTO()
            {
                InvoiceId = InvoiceId,
                ExpenseAmount = float.TryParse(ExpenseAmount, out var expenseAmount) ? expenseAmount : 0,
                InvoiceDescription = InvoiceDescription,
                Timestamp = Timestamp,
            };
        }
    }
}
