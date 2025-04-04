using DTO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class InvoiceCollectionViewModel
    {
        public ObservableCollection<InvoiceViewModel> Invoices { get; set; } = new();

        public void Add(InvoiceDTO invoiceDto)
        {
            Invoices.Add(new InvoiceViewModel()
            {
                InvoiceId = invoiceDto.InvoiceId,
                ExpenseAmount = invoiceDto.ExpenseAmount.ToString(),
                InvoiceDescription = invoiceDto.InvoiceDescription,
                Timestamp = invoiceDto.Timestamp,
            });
        }

        public void Add(List<InvoiceDTO> invoiceDtos)
        {
            foreach (var invoiceDto in invoiceDtos)
            {
                Invoices.Add(new InvoiceViewModel()
                {
                    InvoiceId = invoiceDto.InvoiceId,
                    ExpenseAmount = invoiceDto.ExpenseAmount.ToString(),
                    InvoiceDescription = invoiceDto.InvoiceDescription,
                    Timestamp = invoiceDto.Timestamp,
                });
            }
        }

        public void Clear()
        {
            Invoices.Clear();
        }

        public void RemoveAt(int idx)
        {
            Invoices.RemoveAt(idx);
        }
    }
}
