using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.Source.ViewModels
{
    public class ProductCollectionViewModel
    {
        public ObservableCollection<ProductViewModel> Products { get; set; } = new();

        // Adds a single ProductDTO as a ProductViewModel to the collection.
        public void Add(ProductDTO productDto)
        {
            Products.Add(new ProductViewModel(productDto));
        }

        // Adds a list of ProductDTOs to the collection.
        public void Add(List<ProductDTO> productDtos)
        {
            foreach (var productDto in productDtos)
            {
                Products.Add(new ProductViewModel(productDto));
            }
        }

        // Clears all products from the collection.
        public void Clear()
        {
            Products.Clear();
        }

        // Updates the product at the given index using the provided ProductDTO.
        public void Update(int idx, ProductDTO productDto)
        {
            if (idx < 0 || idx >= Products.Count)
                return;

            var product = Products[idx];
            product.Name = productDto.Name ?? "";
            product.Category = productDto.Category ?? "";
            product.Price = productDto.Price;
            product.EstimatedPrepTime = productDto.EstimatedPrepTime;
            product.Description = productDto.Description ?? "";
        }

        // Removes the product at the given index from the collection.
        public void RemoveAt(int idx)
        {
            if (idx < 0 || idx >= Products.Count)
                return;

            Products.RemoveAt(idx);
        }
    }
}
