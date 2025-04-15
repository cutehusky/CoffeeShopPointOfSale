using System;
using System.Collections.ObjectModel;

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
        
        // TODO: Handle this in client (UI to add/update, and show in table)
        public float Tax
        {
            get => _tax;
            set
            {
                SetProperty(ref _tax, value);
                NotifyPropertyChanged(nameof(TotalPrice));
            }
        }

        private float _expenseAmount = 0;
        public float ExpenseAmount
        {
            get => _expenseAmount;
            set
            {
                SetProperty(ref _expenseAmount, value);
                NotifyPropertyChanged(nameof(TotalPrice));
            }
        }

        private Guid? _ingredientId;
        public Guid? IngredientId
        {
            get => _ingredientId;
            set => SetProperty(ref _ingredientId, value);
        }

        private float _quantity = 1;
        // TODO: Handle this in client (UI to add/update, and show in table)
        public float Quantity
        {
            get => _quantity;
            set
            {
                SetProperty(ref _quantity, value);
                NotifyPropertyChanged(nameof(TotalPrice));
            }
        }

        private float _tax = 0.1f;

        public float TotalPrice => (_quantity * _expenseAmount) * (1 + _tax);
    }
}
