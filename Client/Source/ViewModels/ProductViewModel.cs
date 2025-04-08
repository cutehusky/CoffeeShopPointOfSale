using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Windows.Storage.Streams;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
{
    
    public class ProductIngredientViewModel: ViewModelBase
    {
        private Guid _ingredientId;
        private string _name = "";
        private float _amount = 0;
        private string _unit = "";

        public Guid IngredientId
        {
            get => _ingredientId;
            set => SetProperty(ref _ingredientId, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public float Amount
        {
            get => _amount;
            set => SetProperty(ref _amount, value);
        }
        
        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }
    }

    public class ProductDeviceViewModel: ViewModelBase
    {
        private string _name = "";
        private Guid _deviceId;

        public Guid DeviceId
        {
            get => _deviceId;
            set => SetProperty(ref _deviceId, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
    }
    
    public class ProductViewModel : ViewModelBase
    {
        private Guid _productId;
        private string _name = "";
        private float _price = 0;
        private string _category = "";
        private int _estimatedPrepTime = 0;
        private string _description = "";
        private string _ingredientsSummary = "";
        private string _devicesSummary = "";
        private ObservableCollection<ProductIngredientViewModel> _productIngredientInstances = new();

        private ObservableCollection<ProductDeviceViewModel> _productDeviceInstances = new();
        private Stream? _previewImage;

        public Guid ProductId { get => _productId; set => SetProperty(ref _productId, value); }
        public string Name { get => _name; set => SetProperty(ref _name, value); }
        public float Price { get => _price; set => SetProperty(ref _price, value); }
        public string Category { get => _category; set => SetProperty(ref _category, value); }
        public int EstimatedPrepTime { get => _estimatedPrepTime; set => SetProperty(ref _estimatedPrepTime, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        public ObservableCollection<ProductIngredientViewModel> ProductIngredientInstances
        {
            get => _productIngredientInstances;
            set
            {
                _productIngredientInstances = value;
                OnPropertyChanged(nameof(ProductIngredientInstances));
                // not necessary ?
                // ComputeSummaries(this);
            }
        }

        public ObservableCollection<ProductDeviceViewModel> ProductDeviceInstances
        {
            get => _productDeviceInstances;
            set
            {
                _productDeviceInstances = value;
                OnPropertyChanged(nameof(ProductDeviceInstances));
                // not necessary ?
                // ComputeSummaries(this);
            }
        }

        public Stream? PreviewImage
        {
            get => _previewImage;
            set => SetProperty(ref _previewImage, value);
        }
        
        /// <summary>
        /// A computed summary of the product's ingredients, e.g. "Sugar 10g, water 20ml".
        /// </summary>
        public string IngredientsSummary { 
            get => _ingredientsSummary; 
            set => SetProperty(ref _ingredientsSummary, value); 
        }

        /// <summary>
        /// A computed summary of the product's devices, e.g. "POS Terminal 1, Printer A".
        /// </summary>
        public string DevicesSummary
        {
            get => _devicesSummary; 
            set => SetProperty(ref _devicesSummary, value);
        }
        
        private static void ComputeSummaries(ProductViewModel viewModel)
        {
            if (viewModel.ProductIngredientInstances?.Any() == true)
            {
                viewModel.IngredientsSummary = string.Join(", ",
                    viewModel.ProductIngredientInstances.Select(t => $"{t.Name} {t.Amount}{t.Unit}"));
            }
            else
            {
                viewModel.IngredientsSummary = string.Empty;
            }

            if (viewModel.ProductDeviceInstances?.Any() == true)
            {
                viewModel.DevicesSummary = string.Join(", ",
                    viewModel.ProductDeviceInstances.Select(d => d.Name));
            }
            else
            {
                viewModel.DevicesSummary = string.Empty;
            }
        }

        public static ProductViewModel FromDTO(ProductDTO dto)
        {
            var vm = new ProductViewModel()
            {
                ProductId = dto.ProductId,
                Name = dto.Name ?? "",
                Price = dto.Price ?? 1,
                Category = dto.Category ?? string.Empty,
                EstimatedPrepTime = dto.EstimatedPrepTime ?? 0,
                Description = dto.Description ?? string.Empty,
                ProductDeviceInstances = new ObservableCollection<ProductDeviceViewModel>(
                    dto.ProductDeviceInstances?.Select(d => new ProductDeviceViewModel
                    {
                        DeviceId = d.DeviceId,
                        Name = d.Name ?? string.Empty
                    }) ?? []),
                ProductIngredientInstances = new ObservableCollection<ProductIngredientViewModel>(
                    dto.ProductIngredientInstances?.Select(t => new ProductIngredientViewModel
                    {
                        IngredientId = t.Item1.IngredientId,
                        Name = t.Item1.Name ?? string.Empty,
                        Amount = t.Item2,
                        Unit = t.Item1.Unit ?? string.Empty
                    }) ?? []),
            };
            ComputeSummaries(vm);
            return vm;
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
                ProductIngredients = ProductIngredientInstances
                    .Select(t => Tuple.Create(t.IngredientId, t.Amount))
                    .ToList(),
                ProductDevices = ProductDeviceInstances
                    .Select(t => t.DeviceId)
                    .ToList(),
            };
        }
    }
}
