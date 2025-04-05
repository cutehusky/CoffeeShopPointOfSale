using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class ProductCollectionViewModel
    {
        private readonly ObservableCollection<IngredientDTO> _availableIngredients;
        private readonly ObservableCollection<DeviceDTO> _availableDevices;

        public ProductCollectionViewModel(
            ObservableCollection<IngredientDTO> availableIngredients,
            ObservableCollection<DeviceDTO> availableDevices)
        {
            _availableIngredients = availableIngredients;
            _availableDevices = availableDevices;
        }

        public ObservableCollection<ProductViewModel> Products { get; set; } = new();

        // Add this overload to handle ProductViewModel directly
        public void Add(ProductViewModel productVm)
        {
            Products.Add(productVm);
        }

        // Keep the existing DTO-based Add method
        public void Add(ProductDTO productDto)
        {
            Products.Add(new ProductViewModel(productDto, _availableIngredients, _availableDevices));
        }

        // Updates the product at the given index using the provided ProductDTO
        public void Update(int idx, ProductDTO productDto)
        {
            if (idx < 0 || idx >= Products.Count)
                return;
            Products[idx].Name = productDto.Name!;
            Products[idx].Category = productDto.Category!;
            Products[idx].Price = productDto.Price;
            Products[idx].EstimatedPrepTime = productDto.EstimatedPrepTime;
            Products[idx].Description = productDto.Description!;
            Products[idx].ProductIngredients = productDto.ProductIngredients;
            Products[idx].ProductIngredientInstances = productDto.ProductIngredientInstances;
            Products[idx].ProductDevices = productDto.ProductDevices;
            Products[idx].ProductDeviceInstances = productDto.ProductDeviceInstances;
        }

        // Existing methods remain the same
        public void Clear() => Products.Clear();
        public void RemoveAt(int idx) => Products.RemoveAt(idx);
    }
}