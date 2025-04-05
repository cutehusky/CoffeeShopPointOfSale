using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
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
        private string _devicesSummary;
        private ICollection<Tuple<Guid, float>> _productIngredients;
        private ICollection<Tuple<IngredientDTO, float>> _productIngredientInstances;

        private ICollection<Guid> _productDevices;
        private ICollection<DeviceDTO> _productDeviceInstances;

        private readonly ObservableCollection<IngredientDTO> _availableIngredients;
        private readonly ObservableCollection<DeviceDTO> _availableDevices;

        public Guid ProductId { get => _productId; set => SetProperty(ref _productId, value); }
        public string Name { get => _name; set => SetProperty(ref _name, value); }
        public float? Price { get => _price; set => SetProperty(ref _price, value); }
        public string Category { get => _category; set => SetProperty(ref _category, value); }
        public int? EstimatedPrepTime { get => _estimatedPrepTime; set => SetProperty(ref _estimatedPrepTime, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        public ICollection<Tuple<Guid, float>>? ProductIngredients
        {
            get => _productIngredients;
            set
            {
                _productIngredients = value;
                OnPropertyChanged(nameof(ProductIngredients));
                ComputeSummaries(new ProductDTO
                {
                    ProductIngredients = value,
                    ProductIngredientInstances = _productIngredientInstances
                });
            }
        }

        public ICollection<Tuple<IngredientDTO, float>>? ProductIngredientInstances
        {
            get => _productIngredientInstances;
            set
            {
                _productIngredientInstances = value;
                OnPropertyChanged(nameof(ProductIngredientInstances));
                ComputeSummaries(new ProductDTO
                {
                    ProductIngredients = _productIngredients,
                    ProductIngredientInstances = value
                });
            }
        }

        public ICollection<Guid>? ProductDevices
        {
            get => _productDevices;
            set
            {
                _productDevices = value;
                OnPropertyChanged(nameof(ProductDevices));
                ComputeSummaries(new ProductDTO
                {
                    ProductDevices = value,
                    ProductDeviceInstances = _productDeviceInstances
                });
            }
        }

        public ICollection<DeviceDTO>? ProductDeviceInstances
        {
            get => _productDeviceInstances;
            set
            {
                _productDeviceInstances = value;
                OnPropertyChanged(nameof(ProductDeviceInstances));
                ComputeSummaries(new ProductDTO
                {
                    ProductDevices = _productDevices,
                    ProductDeviceInstances = value
                });
            }
        }

        /// <summary>
        /// A computed summary of the product's ingredients, e.g. "Sugar 10g, water 20ml".
        /// </summary>
        public string IngredientsSummary { get => _ingredientsSummary; set => SetProperty(ref _ingredientsSummary, value); }

        /// <summary>
        /// A computed summary of the product's devices, e.g. "POS Terminal 1, Printer A".
        /// </summary>
        public string DevicesSummary { get => _devicesSummary; set => SetProperty(ref _devicesSummary, value); }


        private void ComputeSummaries(ProductDTO dto)
        {
            if (dto.ProductIngredientInstances?.Any() == true)
            {
                IngredientsSummary = string.Join(", ",
                    dto.ProductIngredientInstances.Select(t => $"{t.Item1.Name} {t.Item2}{t.Item1.Unit}"));
            }
            else if (dto.ProductIngredients?.Any() == true)
            {
                IngredientsSummary = string.Join(", ",
                    dto.ProductIngredients.Select(t =>
                    {
                        var ingredient = _availableIngredients.FirstOrDefault(i => i.IngredientId == t.Item1);
                        return ingredient != null
                            ? $"{ingredient.Name} {t.Item2}{ingredient.Unit}"
                            : $"Unknown Ingredient {t.Item2}";
                    }));
            }
            else
            {
                IngredientsSummary = string.Empty;
            }

            if (dto.ProductDeviceInstances?.Any() == true)
            {
                DevicesSummary = string.Join(", ",
                    dto.ProductDeviceInstances.Select(d => d.Name));
            }
            else if (dto.ProductDevices?.Any() == true)
            {
                DevicesSummary = string.Join(", ",
                    dto.ProductDevices.Select(g =>
                    {
                        var device = _availableDevices.FirstOrDefault(d => d.DeviceId == g);
                        return device?.Name ?? $"Unknown Device ({g})";
                    }));
            }
            else
            {
                DevicesSummary = string.Empty;
            }
        }

        public ProductViewModel(ProductDTO dto,
                          ObservableCollection<IngredientDTO> availableIngredients,
                          ObservableCollection<DeviceDTO> availableDevices)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            _availableIngredients = availableIngredients;
            _availableDevices = availableDevices;

            ProductId = dto.ProductId;
            Name = dto.Name ?? string.Empty;
            Price = dto.Price;
            Category = dto.Category ?? string.Empty;
            EstimatedPrepTime = dto.EstimatedPrepTime;
            Description = dto.Description ?? string.Empty;
            ProductDevices = dto.ProductDevices;
            if (dto.ProductDeviceInstances == null)
            {
                dto.ProductDeviceInstances = availableDevices
                    .Where(d => dto.ProductDevices?.Contains(d.DeviceId) == true)
                    .ToList();
                ProductDeviceInstances = dto.ProductDeviceInstances;
            }


            ProductIngredients = dto.ProductIngredients;
            if (dto.ProductIngredientInstances == null)
            {
                dto.ProductIngredientInstances = availableIngredients
                    .Where(i => dto.ProductIngredients?.Any(t => t.Item1 == i.IngredientId) == true)
                    .Select(i => Tuple.Create(i, dto.ProductIngredients
                        .First(t => t.Item1 == i.IngredientId).Item2))
                    .ToList();
                ProductIngredientInstances = dto.ProductIngredientInstances;
            }
            else
            {
                ProductIngredientInstances = dto.ProductIngredientInstances;
            }

            ComputeSummaries(dto);
        }



        public ProductDTO ToDTO()
        {
            return new ProductDTO
            {
                ProductId = ProductId,
                Name = Name,
                Price = Price,
                Category = Category,
                EstimatedPrepTime = EstimatedPrepTime,
                Description = Description,
                ProductIngredients = ProductIngredients,
                ProductDevices = ProductDevices,
                ProductIngredientInstances = ProductIngredientInstances,
                ProductDeviceInstances = ProductDeviceInstances
            };
        }
    }
}
