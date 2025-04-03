using System;
using System.Linq;
using CoffeeShopPointOfSale.ViewModels;
using DTO;

namespace CoffeeShopPointOfSale.Source.ViewModels
{
    public class ProductViewModel : ViewModelBase
    {
        private Guid _productId;
        private string _name;
        private float? _price;
        private string _category;
        private int? _estimatedPrepTime;
        private string _description;
        private string _ingredientsSummary;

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

        public float? Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        public int? EstimatedPrepTime
        {
            get => _estimatedPrepTime;
            set => SetProperty(ref _estimatedPrepTime, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        /// <summary>
        /// A computed summary of the product's ingredients, e.g. "Sugar 10g, water 20ml".
        /// </summary>
        public string IngredientsSummary
        {
            get => _ingredientsSummary;
            set => SetProperty(ref _ingredientsSummary, value);
        }

        // Parameterless constructor
        public ProductViewModel() { }

        // Constructor to initialize from a ProductDTO instance
        public ProductViewModel(ProductDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            ProductId = dto.ProductId;
            Name = dto.Name ?? string.Empty;
            Price = dto.Price;
            Category = dto.Category ?? string.Empty;
            EstimatedPrepTime = dto.EstimatedPrepTime;
            Description = dto.Description ?? string.Empty;

            // Compute the ingredients summary.
            if (dto.ProductIngredientInstances != null && dto.ProductIngredientInstances.Any())
            {
                // Use detailed ingredient info if available.
                IngredientsSummary = string.Join(", ",
                    dto.ProductIngredientInstances.Select(t => $"{t.Item1.Name} {t.Item2}{t.Item1.Unit}"));
            }
            else if (dto.ProductIngredients != null && dto.ProductIngredients.Any())
            {
                // Fall back to using only the tuple list.
                IngredientsSummary = string.Join(", ",
                    dto.ProductIngredients.Select(t => $"Ingredient({t.Item1}) {t.Item2}"));
            }
            else
            {
                IngredientsSummary = string.Empty;
            }
        }

    }
}
