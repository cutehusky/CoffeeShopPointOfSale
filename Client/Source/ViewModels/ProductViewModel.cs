using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Windows.Storage.Streams;
using DTO;
using Microsoft.UI.Xaml.Media.Imaging;

namespace CoffeeShopPointOfSale.ViewModels
{

    public class ProductIngredientViewModel : ViewModelBase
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
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value <= 0)
                        value = 1;
                    SetProperty(ref _amount, value);
                }
            }
        }

        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }
    }

    public class ProductDeviceViewModel : ViewModelBase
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
        private ObservableCollection<ProductIngredientViewModel> _productIngredientInstances = new();

        private ObservableCollection<ProductDeviceViewModel> _productDeviceInstances = new();
        private Stream? _previewImage;
        private BitmapImage? _previewBitmap;


        public Guid ProductId { get => _productId; set => SetProperty(ref _productId, value); }
        public string Name { get => _name; set => SetProperty(ref _name, value); }
        public float Price 
        { 
            get => _price; 
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value < 0)
                        value = 0;
                    SetProperty(ref _price, value);
                }
            }
        }
        public string Category { get => _category; set => SetProperty(ref _category, value); }
        public int EstimatedPrepTime 
        { 
            get => _estimatedPrepTime; 
            set
            {
                if (value <= 0)
                    value = 1;
                SetProperty(ref _estimatedPrepTime, value);
            }
        }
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

        public BitmapImage? PreviewBitmap
        {
            get => _previewBitmap;
            set => SetProperty(ref _previewBitmap, value);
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
