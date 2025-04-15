namespace CoffeeShopPointOfSale.ViewModels;

using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Linq;

public class ProductReportViewModel : ViewModelBase
{
    public List<DisplayItem<ReportCategory>> Categories { get; } = new()
    {
        new(ReportCategory.TopNSellingProducts, "Top n sản phẩm bán chạy"),
        new(ReportCategory.TopNTotalProducts, "Top n sản phẩm doanh thu cao nhất"),
        new(ReportCategory.PrecentageTotal, "Tỉ trọng doanh thu"),
        new(ReportCategory.SellingOfProducts, "Số lượng bán ra theo từng sản phẩm"),
        new(ReportCategory.TotalOfProducts, "Doanh thu theo từng sản phẩm"),
    };

    public List<DisplayItem<TimeRange>> AvailableTimeRanges { get; } = new()
    {
        new(TimeRange.Daily, "Trong ngày"),
        new(TimeRange.Weekly, "Trong tuần"),
        new(TimeRange.Monthly, "Trong tháng"),
        new(TimeRange.Quarterly, "Trong quý"),
        new(TimeRange.Yearly, "Trong năm"),
    };
    
    private int _initialYear = 2024;

    private DisplayItem<ReportCategory> _selectedCategory;
    private DisplayItem<TimeRange> _selectedTimeRange;

    public ISeries[] Series { get; set; }
    public Axis[] XAxes { get; set; }

    public DisplayItem<ReportCategory> SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (_selectedCategory != value)
            {
                SetProperty(ref _selectedCategory, value, nameof(SelectedCategory));
                SelectedTimeRange = AvailableTimeRanges[0];
                LoadChartForCategory(value.Value);
            }
        }
    }

    public DisplayItem<TimeRange> SelectedTimeRange
    {
        get => _selectedTimeRange;
        set
        {
            if (_selectedTimeRange != value)
            {
                SetProperty(ref _selectedTimeRange, value);
                LoadChartForCategory(SelectedCategory.Value);
            }
        }
    }

    public ProductReportViewModel()
    {
        SelectedCategory = Categories[0];
        SelectedTimeRange = AvailableTimeRanges[0];
    }

    private async void LoadChartForCategory(ReportCategory category)
    {
        var timeRange = SelectedTimeRange.Value;
        var orderService = ServicesProvider.GetService<IOrderService>()!;
        var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;

        int currentYear = DateTime.Today.Year;
        int yearCount = currentYear - _initialYear + 1;
        var seriesList = new List<ISeries>();

        float[] data = Array.Empty<float>();
        string[] labels = Array.Empty<string>();

        switch (category)
        {
            case ReportCategory.TopNSellingProducts:
                switch (timeRange)
                {
                    case TimeRange.Daily:
                        data = new float[24];
                        var today = DateTime.Today;
                        var (ordersToday, _) = await orderService.GetByDateRangeAsync(today.AddDays(-1), today.AddDays(1));

                        foreach (var order in ordersToday)
                        {
                            DateTime date = ConvertUtcToLocal(order.CreatedAt ?? DateTime.MinValue);
                            int hour = date.Hour;
                            data[hour] += order.TotalPrice ?? 0f;
                        }

                        labels = Enumerable.Range(0, 23).Select(i => i.ToString()).ToArray();

                        break;

                    case TimeRange.Weekly:
                        // Daily revenue for current week (Sunday to Saturday)
                        data = new float[7];
                        var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                        var endOfWeek = startOfWeek.AddDays(7);
                        var (ordersWeek, _) = await orderService.GetByDateRangeAsync(startOfWeek, endOfWeek);

                        if (ordersWeek != null)
                        {
                            foreach (var order in ordersWeek)
                            {
                                int dayIndex = ((order.CreatedAt ?? DateTime.MinValue).Date - startOfWeek).Days;
                                if (dayIndex >= 0 && dayIndex < 7)
                                    data[dayIndex] += order.TotalPrice ?? 0f;
                            }
                        }

                        labels = ["Chủ Nhật", "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy"];

                        break;

                    case TimeRange.Monthly:
                        // Daily revenue for current month
                        var firstOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                        var nextMonth = firstOfMonth.AddMonths(1);
                        int daysInMonth = (nextMonth - firstOfMonth).Days;
                        data = new float[daysInMonth];
                        var (ordersMonth, _) = await orderService.GetByDateRangeAsync(firstOfMonth, nextMonth);
                        
                        if (ordersMonth != null)
                        {
                            foreach (var order in ordersMonth)
                            {
                                int dayIndex = ((order.CreatedAt ?? DateTime.MinValue).Date - firstOfMonth).Days;
                                if (dayIndex >= 0 && dayIndex < daysInMonth)
                                    data[dayIndex] += order.TotalPrice ?? 0f;
                            }
                        }

                        labels = Enumerable.Range(1, daysInMonth).Select(i => i.ToString()).ToArray();

                        break;

                    default:
                        data = Array.Empty<float>();
                        break;
                }

                XAxes = new Axis[]
                {
                    new Axis
                    {
                        Labels = labels,
                        LabelsRotation = 0
                    }
                };

                Series = new ISeries[]
                {
                    new ColumnSeries<float>
                    {
                        Values = data,
                        Padding = 0,
                        MaxBarWidth = float.MaxValue
                    }
                };

                break; 
        }

        OnPropertyChanged(nameof(Series));
        OnPropertyChanged(nameof(XAxes));
    }

    static DateTime ConvertUtcToLocal(DateTime utcTime)
    {
        if (utcTime.Kind != DateTimeKind.Utc)
        {
            utcTime = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
        }

        return utcTime.ToLocalTime();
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
