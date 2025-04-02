using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class DetailedOrderViewModel
    {
        private string _name = "";
        private int quantity = 0;
        private string price = "0";
        private string totalPrice = "0";

        public string Name
        {
            get => this._name;
            set
            {
                if (this._name != value)
                {
                    this._name = value;
                }
            }
        }

        public int Quantity
        {
            get => this.quantity;
            set
            {
                if (this.quantity != value)
                {
                    this.quantity = value;
                }
            }
        }

        public string Price
        {
            get => this.price;
            set
            {
                if (this.price != value)
                {
                    this.price = value;
                }
            }
        }

        public string TotalPrice
        {
            get => this.totalPrice;
            set
            {
                if (this.totalPrice != value)
                {
                    this.totalPrice = value;
                }
            }
        }
    }
}
