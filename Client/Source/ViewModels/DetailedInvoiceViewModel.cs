using System;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class DetailedInvoiceViewModel
    {
        public Guid InvoiceId { get; set; } = Guid.Empty;
        public int No { get; set; }
        public string Name { get; set; } = "";
        public string ExpenseAmount { get; set; } = "0";
        public Guid? IngredientId { get; set; }
        public float Quantity { get; set; } = 0;
        public string TotalPrice { get; set; } = "0";
    }
}
