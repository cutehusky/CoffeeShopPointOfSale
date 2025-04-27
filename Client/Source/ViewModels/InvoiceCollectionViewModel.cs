using DTO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class InvoiceCollectionViewModel: ICollectionViewModel<InvoiceDTO>
    {
        public ObservableCollection<InvoiceViewModel> Invoices { get; set; } = new();
        
        public void Add(IEnumerable<InvoiceDTO> invoiceDtos)
        {
            foreach (var invoiceDto in invoiceDtos)
            {
                Invoices.Add(InvoiceViewModel.FromDTO(invoiceDto));
            }
        }

        public void Clear()
        {
            Invoices.Clear();
        }
    }
}
