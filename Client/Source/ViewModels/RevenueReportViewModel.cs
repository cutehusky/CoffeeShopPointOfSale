using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using LiveChartsCore.Kernel.Sketches;
using Microsoft.VisualBasic;
using System.Threading.Tasks;
using DTO;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class RevenueReportViewModel : ViewModelBase
    {
        public List<DisplayItem<ReportCategory>> Categories { get; set; } = new List<DisplayItem<ReportCategory>>
        {
            new DisplayItem<ReportCategory>(ReportCategory.TotalRevenue, "Tổng doanh thu"),
            new DisplayItem<ReportCategory>(ReportCategory.Expenses, "Chi phí"),
            new DisplayItem<ReportCategory>(ReportCategory.Profit, "Lợi nhuận"),
            new DisplayItem<ReportCategory>(ReportCategory.TotalRevenueComparison, "So sánh doanh thu"),
            new DisplayItem<ReportCategory>(ReportCategory.ProfitComparison, "So sánh lợi nhuận"),
        };

        private int _initialYear = 2024;

        private List<DisplayItem<TimeRange>> _availableTimeRanges;
        private DisplayItem<ReportCategory>? _selectedCategory;
        private DisplayItem<TimeRange>? _selectedTimeRange;

        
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

        public List<DisplayItem<TimeRange>> AvailableTimeRanges
        {
            get => _availableTimeRanges;
            set
            {
                _availableTimeRanges = value;
                OnPropertyChanged(nameof(AvailableTimeRanges));
            }
        }

        public DisplayItem<ReportCategory>? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (value != null && _selectedCategory != value)
                {
                    _selectedCategory = null; // avoid duplicate LoadChartForCategory calls
                    LoadTimeRange(value.Value);
                    SelectedTimeRange = AvailableTimeRanges[0];
                    SetProperty(ref _selectedCategory, value);
                    if (SelectedCategory != null && SelectedTimeRange != null)
                        LoadChartForCategory(SelectedCategory.Value, SelectedTimeRange.Value);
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
                    if (SelectedCategory != null && SelectedTimeRange != null)
                        LoadChartForCategory(SelectedCategory.Value, SelectedTimeRange.Value);
                }
            }
        }

        public RevenueReportViewModel()
        {
            SelectedCategory = Categories[0];
        }

        private void LoadTimeRange(ReportCategory? category)
        {
            AvailableTimeRanges = category switch
            {
                ReportCategory.TotalRevenue => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Daily, "Trong ngày"),
                    new DisplayItem<TimeRange>(TimeRange.Weekly, "Trong tuần"),
                    new DisplayItem<TimeRange>(TimeRange.Monthly, "Trong tháng")
                },
                ReportCategory.Expenses => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Quarterly, "Trong quý"),
                    new DisplayItem<TimeRange>(TimeRange.Yearly, "Trong năm")
                },
                ReportCategory.Profit => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Quarterly, "Trong quý"),
                    new DisplayItem<TimeRange>(TimeRange.Yearly, "Trong năm")
                },
                ReportCategory.TotalRevenueComparison => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Quarterly, "Trong quý"),
                },
                ReportCategory.ProfitComparison => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Quarterly, "Trong quý"),
                },
                _ => throw new ArgumentOutOfRangeException(nameof(category), category, null)
            };
        }

        private async void LoadChartForCategory(ReportCategory category, TimeRange timeRange)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
            (var startDate, var endDate) = GetStartAndEndDate(timeRange);

            switch (category)
            {
                case ReportCategory.TotalRevenue:
                    await LoadTotalRevenueChart(orderService, timeRange, startDate, endDate);
                    break;

                case ReportCategory.Expenses:
                    await LoadExpensesChart(invoiceService, timeRange, startDate, endDate);
                    break;

                case ReportCategory.Profit:
                    await LoadProfitChart(orderService, invoiceService, timeRange, startDate, endDate);
                    break;

                case ReportCategory.TotalRevenueComparison:
                    await LoadTotalRevenueComparisonChart(orderService, endDate);
                    break;

                case ReportCategory.ProfitComparison:
                    await LoadProfitComparisonChart(orderService, invoiceService, endDate);
                    break;

                default:
                    RenderChart(Array.Empty<float>(), Array.Empty<string>());
                    break;
            }

            OnPropertyChanged(nameof(Series));
            OnPropertyChanged(nameof(XAxes));
        }

        // Total Revenue
        private async Task LoadTotalRevenueChart(IOrderService orderService, TimeRange timeRange, DateTime startDate, DateTime endDate)
        {
            float[] data;
            string[] labels;

            switch (timeRange)
            {
                case TimeRange.Daily:
                    data = new float[24];
                    var (ordersToday, _) = await orderService.GetByDateRangeAsync(startDate, endDate);
                    foreach (var order in ordersToday)
                    {
                        DateTime date = ConvertUtcToLocal(order.CreatedAt ?? DateTime.MinValue);
                        data[date.Hour] += order.TotalPrice ?? 0f;
                    }
                    labels = Enumerable.Range(0, 24).Select(i => i.ToString()).ToArray();
                    break;

                case TimeRange.Weekly:
                    data = new float[7];
                    var (ordersWeek, _) = await orderService.GetByDateRangeAsync(startDate, endDate);
                    foreach (var order in ordersWeek)
                    {
                        int dayIndex = ((order.CreatedAt ?? DateTime.MinValue).Date - startDate).Days;
                        if (dayIndex >= 0 && dayIndex < 7)
                            data[dayIndex] += order.TotalPrice ?? 0f;
                    }
                    labels = new[] { "Chủ Nhật", "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy" };
                    break;

                case TimeRange.Monthly:
                    int daysInMonth = (endDate - startDate).Days;
                    data = new float[daysInMonth];
                    var (ordersMonth, _) = await orderService.GetByDateRangeAsync(startDate, endDate);
                    foreach (var order in ordersMonth)
                    {
                        int dayIndex = ((order.CreatedAt ?? DateTime.MinValue).Date - startDate).Days;
                        if (dayIndex >= 0 && dayIndex < daysInMonth)
                            data[dayIndex] += order.TotalPrice ?? 0f;
                    }
                    labels = Enumerable.Range(1, daysInMonth).Select(i => i.ToString()).ToArray();
                    break;

                default:
                    data = Array.Empty<float>();
                    labels = Array.Empty<string>();
                    break;
            }

            RenderChart(data, labels);
        }

        // Expenses
        private async Task LoadExpensesChart(IInvoiceService invoiceService, TimeRange timeRange, DateTime startDate, DateTime endDate)
        {
            float[] data;
            string[] labels;

            switch (timeRange)
            {
                case TimeRange.Quarterly:
                    data = new float[4];
                    var (invoiceQuarter, _) = await invoiceService.GetByDateRangeAsync(startDate, endDate);
                    foreach (var invoice in invoiceQuarter)
                    {
                        var created = invoice.Timestamp ?? DateTime.MinValue;
                        int quarterIndex = (created.Month - 1) / 3;
                        if (quarterIndex >= 0 && quarterIndex < 4)
                            data[quarterIndex] += invoice.ExpenseAmount ?? 0f;
                    }
                    labels = new[] { "Qúy 1", "Qúy 2", "Qúy 3", "Qúy 4" };
                    break;

                case TimeRange.Yearly:
                    data = new float[12];
                    var (invoiceYear, _) = await invoiceService.GetByDateRangeAsync(startDate, endDate);
                    foreach (var invoice in invoiceYear)
                    {
                        int monthIndex = (invoice.Timestamp ?? DateTime.MinValue).Month - 1;
                        if (monthIndex >= 0 && monthIndex < 12)
                            data[monthIndex] += invoice.ExpenseAmount ?? 0f;
                    }
                    labels = Enumerable.Range(1, 12).Select(i => $"Tháng {i}").ToArray();
                    break;

                default:
                    data = Array.Empty<float>();
                    labels = Array.Empty<string>();
                    break;
            }

            RenderChart(data, labels);
        }

        // Profit
        private async Task LoadProfitChart(IOrderService orderService, IInvoiceService invoiceService, TimeRange timeRange, DateTime startDate, DateTime endDate)
        {
            float[] data;
            string[] labels;

            switch (timeRange)
            {
                case TimeRange.Quarterly:
                    data = new float[4];
                    var (ordersQuarter, _) = await orderService.GetByDateRangeAsync(startDate, endDate);
                    var (invoicesQuarter, _) = await invoiceService.GetByDateRangeAsync(startDate, endDate);
                    AccumulateProfitData(data, ordersQuarter, invoicesQuarter, byQuarter: true);
                    labels = new[] { "Qúy 1", "Qúy 2", "Qúy 3", "Qúy 4" };
                    break;

                case TimeRange.Yearly:
                    data = new float[12];
                    var (ordersYear, _) = await orderService.GetByDateRangeAsync(startDate, endDate);
                    var (invoicesYear, _) = await invoiceService.GetByDateRangeAsync(startDate, endDate);
                    AccumulateProfitData(data, ordersYear, invoicesYear, byQuarter: false);
                    labels = Enumerable.Range(1, 12).Select(i => $"Tháng {i}").ToArray();
                    break;

                default:
                    data = Array.Empty<float>();
                    labels = Array.Empty<string>();
                    break;
            }

            RenderChart(data, labels);
        }

        // Comparison Chart Helpers
        private async Task LoadTotalRevenueComparisonChart(IOrderService orderService, DateTime endDate)
        {
            int yearCount = endDate.Year - _initialYear + 1;
            var allSeries = new List<ColumnSeries<float>>();
            string[] labels = new[] { "Qúy 1", "Qúy 2", "Qúy 3", "Qúy 4" };

            for (int i = 0; i < yearCount; i++)
            {
                var year = _initialYear + i;
                var (start, end) = (new DateTime(year, 1, 1), new DateTime(year + 1, 1, 1));
                var (ordersYear, _) = await orderService.GetByDateRangeAsync(start, end);
                var data = new float[4];

                foreach (var order in ordersYear)
                {
                    int quarterIndex = ((order.CreatedAt ?? DateTime.MinValue).Month - 1) / 3;
                    if (quarterIndex >= 0 && quarterIndex < 4)
                        data[quarterIndex] += order.TotalPrice ?? 0f;
                }

                allSeries.Add(new ColumnSeries<float>
                {
                    Values = data,
                    Name = year.ToString(),
                    Padding = 0,
                    MaxBarWidth = float.MaxValue
                });
            }

            RenderChart(allSeries, labels);
        }

        private async Task LoadProfitComparisonChart(IOrderService orderService, IInvoiceService invoiceService, DateTime endDate)
        {
            int yearCount = endDate.Year - _initialYear + 1;
            var allSeries = new List<ColumnSeries<float>>();
            string[] labels = new[] { "Qúy 1", "Qúy 2", "Qúy 3", "Qúy 4" };

            for (int i = 0; i < yearCount; i++)
            {
                var year = _initialYear + i;
                var (start, end) = (new DateTime(year, 1, 1), new DateTime(year + 1, 1, 1));
                var (ordersYear, _) = await orderService.GetByDateRangeAsync(start, end);
                var (invoicesYear, _) = await invoiceService.GetByDateRangeAsync(start, end);

                var data = new float[4];
                AccumulateProfitData(data, ordersYear, invoicesYear, byQuarter: true);

                allSeries.Add(new ColumnSeries<float>
                {
                    Values = data,
                    Name = year.ToString(),
                    Padding = 0,
                    MaxBarWidth = float.MaxValue
                });
            }

            RenderChart(allSeries, labels);
        }

        // Helper: Calculate profit
        private void AccumulateProfitData(float[] data, IEnumerable<OrderDTO> orders, IEnumerable<InvoiceDTO> invoices, bool byQuarter)
        {
            foreach (var order in orders)
            {
                var date = order.CreatedAt ?? DateTime.MinValue;
                int index = byQuarter ? (date.Month - 1) / 3 : date.Month - 1;
                if (index >= 0 && index < data.Length)
                    data[index] += order.TotalPrice ?? 0f;
            }

            foreach (var invoice in invoices)
            {
                var date = invoice.Timestamp ?? DateTime.MinValue;
                int index = byQuarter ? (date.Month - 1) / 3 : date.Month - 1;
                if (index >= 0 && index < data.Length)
                    data[index] -= invoice.ExpenseAmount ?? 0f;
            }
        }

        private void RenderChart(float[] data, string[] labels, string? seriesName = null, double rotation = 0)
        {
            XAxes.Clear();
            XAxes.Add(
                new Axis 
                { 
                    Labels = labels, 
                    LabelsRotation = rotation
                });

            Series.Clear();
            Series.Add(new ColumnSeries<float>
            {
                Values = data,
                Name = seriesName,
                Padding = 0,
                MaxBarWidth = float.MaxValue,
                Fill = new SolidColorPaint(SKColor.Parse("#AF8F6F")),
                Stroke = null,
            });
        }

        private void RenderChart(IEnumerable<ColumnSeries<float>> seriesCollection, string[] labels, double rotation = 0)
        {
            XAxes.Clear();
            XAxes.Add(new Axis
            {
                Labels = labels,
                LabelsRotation = rotation
            });

            Series.Clear();
            foreach (var series in seriesCollection)
            {
                Series.Add(series);
            }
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
            TotalRevenue,
            Expenses,
            Profit,
            TotalRevenueComparison,
            ProfitComparison,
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
}
