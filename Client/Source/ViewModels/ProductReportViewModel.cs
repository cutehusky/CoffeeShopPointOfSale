using System.Collections.ObjectModel;
using DTO;
using LiveChartsCore.Kernel.Sketches;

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
        new(ReportCategory.PrecentageTotal, "Tỉ trọng doanh thu"),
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
                SelectedLimitRange = AvailableLimitRanges[0];
                SelectedTimeRange = AvailableTimeRanges[0];
                SetProperty(ref _selectedCategory, value);
                if (SelectedCategory != null && SelectedLimitRange != null && SelectedTimeRange != null)
                    LoadChartForCategory(SelectedCategory.Value, 
                        SelectedTimeRange.Value, SelectedLimitRange.Value);
            }
        }
    }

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
                endDate = startDate.AddYears(1);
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
            UpdateChart(pcList.Select(pc => pc.Total).ToList(),
                pcList.Select(pc => pc.Name).ToList());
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
        PrecentageTotal,
        SellingOfProducts,
        TotalOfProducts,
    }

    public enum TimeRange
    {
        Daily,
        Weekly,
        Monthly,
        Quarterly,
        Yearly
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
