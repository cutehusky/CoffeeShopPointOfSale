using DTO;
using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class DisplayItem
    {
        public string Key { get; set; } = "";
        public string Value { get; set; } = "";
    }

    public class LLMSearchViewModel : ViewModelBase
    {
        private DataTypes _dataType;
        private object? _dtoFormat;
        private ObservableCollection<DisplayItem> _flatData = new();

        public enum DataTypes
        {
            Order,
            Ingredient,
            Product,
            Invoice,
            Device,
            Chart
        }

        public DataTypes DataType
        {
            get => _dataType;
            set
            {
                if (!EqualityComparer<DataTypes>.Default.Equals(_dataType, value))
                {
                    _dataType = value;
                    OnPropertyChanged(nameof(DataType));
                    LoadData();
                }
            }
        }

        public object? DTOFormat
        {
            get => _dtoFormat;
            set
            {
                if (!EqualityComparer<object?>.Default.Equals(_dtoFormat, value))
                {
                    _dtoFormat = value;
                    OnPropertyChanged(nameof(DTOFormat));

                    if (DataType == DataTypes.Chart)
                    {
                        UpdateChart(value);
                    } else
                    {
                        FlatData = ExtractFlatData(value);
                    }
                }
            }
        }

        public ObservableCollection<DisplayItem> FlatData
        {
            get => _flatData;
            private set => SetProperty(ref _flatData, value);
        }

        public ObservableCollection<ISeries> Series { get; set; } = new()
        {
            new ColumnSeries<int>
            {
                Values = [],
                Padding = 0,
                MaxBarWidth = int.MaxValue
            }
        };

        public ObservableCollection<ICartesianAxis> XAxes { get; set; } = new()
        {
            new Axis
            {
                Labels = [],
                LabelsRotation = 0
            }
        };


        private void LoadData()
        {
            DTOFormat = DataType switch
            {
                DataTypes.Device => new DeviceDTO(),
                DataTypes.Ingredient => new IngredientDTO(),
                DataTypes.Product => new ProductDTO(),
                DataTypes.Invoice => new InvoiceDTO(),
                DataTypes.Order => new OrderDTO(),
                DataTypes.Chart => null, // handle chart separately
                _ => null
            };
        }

        private ObservableCollection<DisplayItem> ExtractFlatData(object? dto)
        {
            var result = new ObservableCollection<DisplayItem>();

            if (dto == null)
            {
                return result;
            }

            // If dto is a collection (e.g., array or list) and not a string, loop through the items
            if (dto is System.Collections.IEnumerable collection && dto is not string)
            {
                int index = 0;
                foreach (var item in collection)
                {
                    if (item == null) continue;

                    Type itemType = item.GetType();
                    var properties = itemType.GetProperties();

                    foreach (var property in properties)
                    {
                        // Skip nested complex types except string
                        if (property.PropertyType.IsClass && property.PropertyType != typeof(string))
                        {
                            if (typeof(System.Collections.IEnumerable).IsAssignableFrom(property.PropertyType))
                                continue;

                            continue;
                        }

                        var key = $"[{index}] {property.Name}";
                        var value = property.GetValue(item)?.ToString() ?? "null";

                        result.Add(new DisplayItem
                        {
                            Key = key,
                            Value = value
                        });
                    }

                    index++;
                }
            }
            return result;
        }

        private void UpdateChart(object? data)
        {
            if (data is IEnumerable<object> collection)
            {
                var labels = new List<string>();
                var values = new List<int>();

                foreach (var item in collection)
                {
                    var labelProp = item.GetType().GetProperty("label", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                    var valueProp = item.GetType().GetProperty("value", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                    var label = labelProp?.GetValue(item)?.ToString() ?? "N/A";
                    var rawValue = valueProp?.GetValue(item);
                    var value = rawValue is int i ? i : Convert.ToInt32(rawValue ?? 0);

                    labels.Add(label);
                    values.Add(value);
                }

                // Update chart series
                if (Series.OfType<ColumnSeries<int>>().FirstOrDefault() is ColumnSeries<int> columnSeries)
                {
                    columnSeries.Values = values;
                }

                if (XAxes.FirstOrDefault() is Axis axis)
                {
                    axis.Labels = labels;
                }

                OnPropertyChanged(nameof(Series));
                OnPropertyChanged(nameof(XAxes));
            }
        }
    }
}
