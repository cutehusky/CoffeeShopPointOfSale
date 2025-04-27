using System;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class DetailedOrderViewModel : ViewModelBase
    {
        
        private string _name = "";
        private int _quantity;
        private float _price;
        private float _estimatedPrepTime;
        private Guid? _productId;

        public Guid? ProductId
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
                if (!float.IsNaN(value))
                {
                    if (value <= 0)
                        value = 1;
                    SetProperty(ref _quantity, value);
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        public float Price
        {
            get => _price;
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value <= 0)
                        value = 1;
                    SetProperty(ref _price, value);
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        public int EstimatedPrepTime
        {
            get => (int)_estimatedPrepTime;
            set
            {
                if (value <= 0)
                    value = 1;
                SetProperty(ref _estimatedPrepTime, value);
            }
        }

        public float TotalPrice => Price * Quantity;
    }
}
