using System;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class DetailedOrderViewModel: ViewModelBase
    {
        
        private string _name = "";
        private int _quantity;
        private float _price;
        private float _estimatedPrepTime;
        private Guid _productId;

        public Guid ProductId
        {
            get => _productId;
            set => SetProperty(ref _productId, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value != null && value > 0)
                {
                    SetProperty(ref _quantity, value);
                    NotifyPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        public float Price
        {
            get => _price;
            set
            {
                SetProperty(ref _price, value);
                NotifyPropertyChanged(nameof(TotalPrice));
            }
        }

        public int EstimatedPrepTime
        {
            get => (int)_estimatedPrepTime;
            set => SetProperty(ref _estimatedPrepTime, value);
        }

        public float TotalPrice => Price * Quantity;
    }
}
