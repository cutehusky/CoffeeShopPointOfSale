using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class DetailedOrderViewModel: ViewModelBase
    {
        
        private string _name = "";
        private int _quantity;
        private float _price;
        private string _totalPrice = "";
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
                    SetProperty(ref _quantity, value);
            }
        }

        public float Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public string TotalPrice
        {
            get => _totalPrice;
            set => SetProperty(ref _totalPrice, value);
        }
    }
}
