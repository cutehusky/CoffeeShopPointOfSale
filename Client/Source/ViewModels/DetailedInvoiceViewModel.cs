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
        public float Tax
        {
            get => _tax;
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value < 0)
                        value = 0;
                    SetProperty(ref _tax, value);
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        private float _expenseAmount = 0;
        public float ExpenseAmount
        {
            get => _expenseAmount;
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value < 0)
                        value = 0;
                    SetProperty(ref _expenseAmount, value);
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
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
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value <= 0)
                        value = 1;
                    SetProperty(ref _quantity, value);
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        private float _tax = 0.1f;

        public float TotalPrice => (_quantity * _expenseAmount) * (1 + _tax);
    }
}
