using System.Collections.ObjectModel;
using DTO;
using LiveChartsCore.Kernel.Sketches;
using Microsoft.UI.Xaml;

namespace CoffeeShopPointOfSale.ViewModels;

using Services;
using Services.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Linq;

public class ProductReportViewModel : ViewModelBase
{
    public List<DisplayItem<ReportCategory>> Categories { get; } =
    [
        new(ReportCategory.TopNSellingProducts, "Top n sản phẩm bán chạy"),
        new(ReportCategory.TopNTotalProducts, "Top n sản phẩm doanh thu cao nhất"),
        new(ReportCategory.PercentageTotal, "Tỉ trọng doanh thu"),
        new(ReportCategory.PercentageSelling, "Tỉ trọng sản phẩm bán ra"),
        new(ReportCategory.SellingOfProducts, "Số lượng bán ra theo từng sản phẩm"),
        new(ReportCategory.TotalOfProducts, "Doanh thu theo từng sản phẩm")
    ];

    public List<DisplayItem<TimeRange>> AvailableTimeRanges { get; } =
    [
        new(TimeRange.Daily, "Trong ngày"),
        new(TimeRange.Weekly, "Trong tuần"),
        new(TimeRange.Monthly, "Trong tháng"),
        new(TimeRange.Quarterly, "Trong quý"),
        new(TimeRange.Yearly, "Trong năm")
    ];
    
    public List<DisplayItem<int>> AvailableLimitRanges { get; } =
    [
        new(5, "5"),
        new(10, "10"),
        new(20, "20")
    ];

    
    private int _initialYear = 2024;

    private DisplayItem<ReportCategory>? _selectedCategory;
    private DisplayItem<TimeRange>? _selectedTimeRange;
    private DisplayItem<int>? _selectedLimitRange;

    public ObservableCollection<ISeries> Series { get; set; } = new()
    {
        new ColumnSeries<int>
        {
            Values = [],
            Padding = 0,
            MaxBarWidth = int.MaxValue
        }
    };

    public ObservableCollection<ICartesianAxis> XAxes { get; set; } = new ()
    {
        new Axis
        {
            Labels = [],
            LabelsRotation = 0
        }
    };
    
    public DisplayItem<int>? SelectedLimitRange
    {
        get => _selectedLimitRange;
        set
        {
            if (_selectedLimitRange != value)
            {
                SetProperty(ref _selectedLimitRange, value);
                if (SelectedCategory != null && SelectedLimitRange != null && SelectedTimeRange != null)
                    LoadChartForCategory(SelectedCategory.Value, 
                        SelectedTimeRange.Value, SelectedLimitRange.Value);
            }
        }
    }

    public DisplayItem<ReportCategory>? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (_selectedCategory != value)
            {
                _selectedCategory = null; // avoid duplicate LoadChartForCategory calls
                SelectedLimitRange = AvailableLimitRanges[0];
                SelectedTimeRange = AvailableTimeRanges[0];
                SelectedProduct = Products.Count > 0 ? Products[0]: null;
                SetProperty(ref _selectedCategory, value);
                OnPropertyChanged(nameof(ShowProductSelection));
                OnPropertyChanged(nameof(ShowLimitRangeSelection));
                if (SelectedCategory != null && SelectedLimitRange != null && SelectedTimeRange != null)
                    LoadChartForCategory(SelectedCategory.Value, 
                        SelectedTimeRange.Value, SelectedLimitRange.Value);
            }
        }
    }
    
    public ObservableCollection<ProductDTO> Products { get; set; } = new();
    
    private ProductDTO? _selectedProduct;
    public ProductDTO? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (_selectedProduct != value)
            {
                SetProperty(ref _selectedProduct, value);
                if (_selectedCategory == null || 
                    (_selectedCategory.Value != ReportCategory.SellingOfProducts && 
                    _selectedCategory.Value != ReportCategory.TotalOfProducts))
                {
                    return;
                }
                if (SelectedCategory != null && SelectedLimitRange != null && SelectedTimeRange != null)
                    LoadChartForCategory(SelectedCategory.Value, 
                        SelectedTimeRange.Value, SelectedLimitRange.Value);
            }
        }
    }

    public Visibility ShowProductSelection => 
        SelectedCategory != null && 
        (SelectedCategory.Value == ReportCategory.SellingOfProducts || 
         SelectedCategory.Value == ReportCategory.TotalOfProducts) ? Visibility.Visible : Visibility.Collapsed;
    
    public Visibility ShowLimitRangeSelection => 
        SelectedCategory != null && 
        (SelectedCategory.Value == ReportCategory.TopNSellingProducts || 
         SelectedCategory.Value == ReportCategory.TopNTotalProducts) ? Visibility.Visible : Visibility.Collapsed;

    public DisplayItem<TimeRange>? SelectedTimeRange
    {
        get => _selectedTimeRange;
        set
        {
            if (_selectedTimeRange != value)
            {
                SetProperty(ref _selectedTimeRange, value);
                if (SelectedCategory != null && SelectedLimitRange != null && SelectedTimeRange != null)
                    LoadChartForCategory(SelectedCategory.Value, 
                        SelectedTimeRange.Value, SelectedLimitRange.Value);
            }
        }
    }

    public ProductReportViewModel()
    {
        SelectedCategory = Categories[0];
        LoadProducts();
    }
    
    public async void LoadProducts()
    {
        var productService = ServicesProvider.GetService<IProductService>()!;
        var (products, _) = await productService.GetAll(0, 0, 0);
        Products.Clear();
        foreach (var product in products)
        {
            Products.Add(product);
        }
        SelectedProduct = Products.Count > 0 ? Products[0] : null;
    }

    private Tuple<DateTime, DateTime> GetStartAndEndDate(TimeRange timeRange)
    {
        var today = DateTime.UtcNow.Date;
        DateTime startDate;
        DateTime endDate;
        switch (timeRange)
        {
            case TimeRange.Daily:
                startDate = today.AddDays(-1);
                endDate = today.AddDays(1);
                break;
            case TimeRange.Weekly:
                startDate = today.AddDays(-(int)today.DayOfWeek);
                endDate = startDate.AddDays(7);
                break;
            case TimeRange.Monthly:
                startDate = new DateTime(today.Year, today.Month, 1);
                endDate = startDate.AddMonths(1);
                break;
            case TimeRange.Quarterly:
                startDate = new DateTime(today.Year, 1, 1);
                if (today.Month > 3)
                    startDate = new DateTime(today.Year, 4, 1);
                else if (today.Month > 6)
                    startDate = new DateTime(today.Year, 7, 1);
                else if (today.Month > 9)
                    startDate = new DateTime(today.Year, 10, 1);
                endDate = startDate.AddMonths(3);
                break;
            case TimeRange.Yearly:
                startDate = new DateTime(today.Year, 1, 1);
                endDate = startDate.AddYears(1);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(timeRange), timeRange, null);
        }

        return Tuple.Create(startDate, endDate);
    }
    
    private async void LoadChartForCategory(ReportCategory category, 
        TimeRange timeRange, int limitRange)
    {
        var productService = ServicesProvider.GetService<IProductService>()!;
        var (startDate, endDate) = GetStartAndEndDate(timeRange);
        if (category == ReportCategory.TopNSellingProducts)
        {
            var (pcList, _) = await productService.CountByDateRangeAsync(startDate,
                endDate, limitRange, 0); 
            UpdateChart(pcList.Select(pc => pc.Quantity).ToList(), pcList.Select(pc => pc.Name).ToList());
        } else if (category == ReportCategory.TopNTotalProducts)
        {
            var (pcList, _) = await productService.TotalByDateRangeAsync(startDate,
                endDate, limitRange, 0); 
            UpdateChart<float>(pcList.Select(pc => pc.Total).ToList(),
                pcList.Select(pc => pc.Name).ToList());
        }  else if (category == ReportCategory.PercentageSelling)
        {
            var (pcList, _) = await productService.PercentageOfCountByDateRangeAsync(startDate, endDate); 
            UpdateChart<float>(pcList.Select(pc => pc.Percentage).ToList(),
                pcList.Select(pc => pc.Name).ToList()); 
        } else if (category == ReportCategory.PercentageTotal)
        {
            var (pcList, _) = await productService.PercentageOfTotalByDateRangeAsync(startDate, endDate); 
            UpdateChart<float>(pcList.Select(pc => pc.Percentage).ToList(),
                pcList.Select(pc => pc.Name).ToList()); 
        } else if (category == ReportCategory.SellingOfProducts)
        {
            if (_selectedProduct == null)
                return;
            startDate = DateTime.MinValue;
            endDate = DateTime.MaxValue; // TODO: Add filter for date range
            var (pcList, _) = await productService.CountProductByDateRangeAsync(_selectedProduct.ProductId, 
                startDate, endDate, timeRange);
            switch (timeRange)
            {
                case TimeRange.Daily:
                    UpdateChart(pcList.Select(pc => pc.Quantity).ToList(),
                        pcList.Select(pc => pc.Date.ToString("dd/MM/yyyy")).ToList());
                    break;
                case TimeRange.Weekly:
                    UpdateChart(pcList.Select(pc => pc.Quantity).ToList(), 
                        pcList.Select(pc => pc.Week + "/" + pc.Year).ToList());
                    break;
                case TimeRange.Monthly:
                    UpdateChart(pcList.Select(pc => pc.Quantity).ToList(),
                        pcList.Select(pc => pc.Month + "/" + pc.Year).ToList());
                    break;
                case TimeRange.Quarterly:
                    UpdateChart(pcList.Select(pc => pc.Quantity).ToList(), 
                        pcList.Select(pc => pc.Quarter + "/" + pc.Year).ToList());
                    break;
                case TimeRange.Yearly:
                    UpdateChart(pcList.Select(pc => pc.Quantity).ToList(), 
                        pcList.Select(pc => pc.Year.ToString()).ToList());
                    break;
            }
        }else if (category == ReportCategory.TotalOfProducts)
        {
            if (_selectedProduct == null)
                return;
            startDate = DateTime.MinValue;
            endDate = DateTime.MaxValue; // TODO: Add filter for date range
            var (pcList, _) = await productService.TotalProductByDateRangeAsync(_selectedProduct.ProductId, startDate, endDate, timeRange);
            switch (timeRange)
            {
                case TimeRange.Daily:
                    UpdateChart(pcList.Select(pc => pc.Total).ToList(),
                        pcList.Select(pc => pc.Date.ToString("dd/MM/yyyy")).ToList());
                    break;
                case TimeRange.Weekly:
                    UpdateChart(pcList.Select(pc => pc.Total).ToList(), 
                        pcList.Select(pc => pc.Week + "/" + pc.Year).ToList());
                    break;
                case TimeRange.Monthly:
                    UpdateChart(pcList.Select(pc => pc.Total).ToList(),
                        pcList.Select(pc => pc.Month + "/" + pc.Year).ToList());
                    break;
                case TimeRange.Quarterly:
                    UpdateChart(pcList.Select(pc => pc.Total).ToList(), 
                        pcList.Select(pc => pc.Quarter + "/" + pc.Year).ToList());
                    break;
                case TimeRange.Yearly:
                    UpdateChart(pcList.Select(pc => pc.Total).ToList(), 
                        pcList.Select(pc => pc.Year.ToString()).ToList());
                    break;
            }
        }
    }
    
    private void UpdateChart<T>(IList<T> data, IList<string> labels)
    {
        Series.Clear();
        XAxes.Clear();
        XAxes.Add(new Axis
        {
            Labels = labels,
            LabelsRotation = 0
        });
        
        Series.Add(
            new ColumnSeries<T>
            {
                Values = data,
                Padding = 0,
                MaxBarWidth = double.MaxValue,
            });
        
        OnPropertyChanged(nameof(Series));
        OnPropertyChanged(nameof(XAxes));
    }

    public enum ReportCategory
    {
        TopNSellingProducts,
        TopNTotalProducts,
        PercentageSelling,
        PercentageTotal,
        SellingOfProducts,
        TotalOfProducts,
    }
    
    public enum ChartType
    {
        Column,
        Line,
        Bar
    }

    public class DisplayItem<T>
    {
        public T Value { get; set; }
        public string DisplayName { get; set; }

        public DisplayItem(T value, string displayName)
        {
            Value = value;
            DisplayName = displayName;
        }

        public override string ToString() => DisplayName;
    }
}
