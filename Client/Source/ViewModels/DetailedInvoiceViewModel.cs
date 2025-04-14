using DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class DetailedInvoiceViewModel : ViewModelBase
    {
        private Guid _invoiceId = Guid.Empty;
        public Guid InvoiceId
        {
            get => _invoiceId;
            set => SetProperty(ref _invoiceId, value);
        }

        private int _no;
        public int No
        {
            get => _no;
            set => SetProperty(ref _no, value);
        }

        private string _name = "";
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _expenseAmount = "0";
        public string ExpenseAmount
        {
            get => _expenseAmount;
            set => SetProperty(ref _expenseAmount, value);
        }

        private Guid? _ingredientId;
        public Guid? IngredientId
        {
            get => _ingredientId;
            set => SetProperty(ref _ingredientId, value);
        }

        private float _quantity = 1;
        public float Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        private string _totalPrice = "0";
        public string TotalPrice
        {
            get => _totalPrice;
            set => SetProperty(ref _totalPrice, value);
        }

        public InvoiceDTO ToDTO(InvoiceViewModel currentInvoice)
        {
            return new InvoiceDTO()
            {
                InvoiceId = currentInvoice.InvoiceId,
                ExpenseAmount = float.Parse(currentInvoice.ExpenseAmount ?? "0"),
                InvoiceDescription = currentInvoice.InvoiceDescription,
                Timestamp = currentInvoice.Timestamp,
                InvoiceDetail = new List<InvoiceDetailDTO>
            {
                new InvoiceDetailDTO
                {
                    No = No,
                    Name = Name,
                    ExpenseAmount = float.TryParse(ExpenseAmount, out var expense) ? expense : 0,
                    IngredientId = IngredientId,
                    Quantity = Quantity
                }
            }
            };
        }
    }

}
