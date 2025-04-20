using DTO;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class InvoiceViewModel : ViewModelBase
    {
        private Guid _invoiceId;
        private string? _invoiceDescription;
        private DateTime? _timestamp = DateTime.Now;
        private string _name = "";
        
        public FullObservableCollection<DetailedInvoiceViewModel> Invoices { get; } = [];
        
        public InvoiceViewModel()
        {
            Invoices.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(ExpenseAmount));
                OnPropertyChanged(nameof(InvoicePriceBeforeTax));
                OnPropertyChanged(nameof(TaxPrice));
            };
            Invoices.CollectionItemChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(ExpenseAmount));
                OnPropertyChanged(nameof(InvoicePriceBeforeTax));
                OnPropertyChanged(nameof(TaxPrice));
            };
        }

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

        // TODO: Handle this in client (UI to add/update, and show in table)
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public DateTime? Timestamp
        {
            get => _timestamp;
            set => SetProperty(ref _timestamp, value);
        }
        
        public float ExpenseAmount => Invoices.Sum(x => x.ExpenseAmount * x.Quantity * (1 + x.Tax));

        public float InvoicePriceBeforeTax => Invoices.Sum(x => x.ExpenseAmount * x.Quantity);

        public float TaxPrice => Invoices.Sum(x => x.Tax * x.ExpenseAmount * x.Quantity);

        public static InvoiceViewModel FromDTO(InvoiceDTO invoiceDto)
        {
            var vm = new InvoiceViewModel()
            {
                InvoiceId = invoiceDto.InvoiceId,
                Name = invoiceDto.Name ?? "",
                InvoiceDescription = invoiceDto.InvoiceDescription,
                Timestamp = invoiceDto.Timestamp,
            };
            
            var detailedInvoices = invoiceDto.InvoiceDetail;
            if (detailedInvoices == null) 
                return vm;
            foreach (var detailedInvoice in detailedInvoices)
            {
                var productViewModel = new DetailedInvoiceViewModel
                {
                    No = detailedInvoice.No,
                    Name = detailedInvoice.Name ?? "",
                    ExpenseAmount = detailedInvoice.ExpenseAmount,
                    Tax = detailedInvoice.Tax ?? 0,
                    IngredientId = detailedInvoice.IngredientId ?? null,
                    Quantity = detailedInvoice.Quantity,
                };
                vm.Invoices.Add(productViewModel);
            }
            return vm;
        }
        public InvoiceDTO ToDTO()
        {
            return new InvoiceDTO()
            {
                InvoiceId = InvoiceId,
                InvoiceDescription = InvoiceDescription,
                Name = Name,
                ExpenseAmount = ExpenseAmount,
                //Timestamp = Timestamp, // TODO: should be set in backend ?
                InvoiceDetail = Invoices.Select(detailedInvoice => new InvoiceDetailDTO()
                {
                    No = detailedInvoice.No,
                    Name = detailedInvoice.Name,
                    Tax = detailedInvoice.Tax,
                    ExpenseAmount = detailedInvoice.ExpenseAmount,
                    IngredientId = detailedInvoice.IngredientId,
                    Quantity = detailedInvoice.Quantity
                }).ToList()
            };
        }
    }
}
