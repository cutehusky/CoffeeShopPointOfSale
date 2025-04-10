using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class RevenueReportViewModel : ViewModelBase
    {
        public List<DisplayItem<ReportCategory>> Categories { get; set; }

        private List<DisplayItem<TimeRange>> _availableTimeRanges;
        private DisplayItem<ReportCategory> _selectedCategory;
        private DisplayItem<TimeRange> _selectedTimeRange;

        public ISeries[] Series { get; set; }

        public List<DisplayItem<TimeRange>> AvailableTimeRanges
        {
            get => _availableTimeRanges;
            set
            {
                _availableTimeRanges = value;
                OnPropertyChanged(nameof(AvailableTimeRanges));
            }
        }

        public DisplayItem<ReportCategory> SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (_selectedCategory != value)
                {
                    SetProperty(ref _selectedCategory, value, nameof(SelectedCategory));
                    OnPropertyChanged(nameof(SelectedCategory));

                    LoadTimeRange(value.Value);

                    SelectedTimeRange = AvailableTimeRanges?[0];
                    OnPropertyChanged(nameof(AvailableTimeRanges));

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
                    SetProperty(ref _selectedTimeRange, value, nameof(SelectedTimeRange));
                    OnPropertyChanged(nameof(SelectedTimeRange));

                    LoadChartForCategory(SelectedCategory?.Value ?? ReportCategory.TotalRevenue);
                }
            }
        }

        public RevenueReportViewModel()
        {
            Categories = new List<DisplayItem<ReportCategory>>
            {
                new DisplayItem<ReportCategory>(ReportCategory.TotalRevenue, "Tổng doanh thu"),
                new DisplayItem<ReportCategory>(ReportCategory.Profit, "Lợi nhuận")
            };

            SelectedCategory = Categories[0];
        }

        private void LoadTimeRange(ReportCategory category)
        {
            AvailableTimeRanges = category switch
            {
                ReportCategory.TotalRevenue => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Daily, "Hàng ngày"),
                    new DisplayItem<TimeRange>(TimeRange.Weekly, "Hàng tuần"),
                    new DisplayItem<TimeRange>(TimeRange.Monthly, "Hàng tháng")
                },
                ReportCategory.Profit => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Quarterly, "Hàng quý"),
                    new DisplayItem<TimeRange>(TimeRange.Yearly, "Hàng năm")
                },
                _ => throw new ArgumentOutOfRangeException(nameof(category), category, null)
            };
        }
        private async void LoadChartForCategory(ReportCategory category)
        {
            var timeRange = SelectedTimeRange?.Value ?? TimeRange.Daily;
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            float[] data;

            switch (category)
            {
                case ReportCategory.TotalRevenue:
                    switch (timeRange)
                    {
                        case TimeRange.Daily:
                            // Hourly revenue for today
                            data = new float[24];
                            var today = DateTime.Today;
                            var (ordersToday, _) = await orderService.GetByDateRangeAsync(today, today.AddDays(1));
                            foreach (var order in ordersToday)
                            {
                                int hour = (order.CreatedAt ?? DateTime.MinValue).Hour;
                                data[hour] += order.TotalPrice ?? 0f;
                            }
                            break;

                        case TimeRange.Weekly:
                            // Daily revenue for current week (Sunday to Saturday)
                            data = new float[7];
                            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                            var endOfWeek = startOfWeek.AddDays(7);
                            var (ordersWeek, _) = await orderService.GetByDateRangeAsync(startOfWeek, endOfWeek);
                            foreach (var order in ordersWeek)
                            {
                                int dayIndex = ((order.CreatedAt ?? DateTime.MinValue).Date - startOfWeek).Days;
                                if (dayIndex >= 0 && dayIndex < 7)
                                    data[dayIndex] += order.TotalPrice ?? 0f;
                            }
                            break;

                        case TimeRange.Monthly:
                            // Daily revenue for current month
                            var firstOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                            var nextMonth = firstOfMonth.AddMonths(1);
                            int daysInMonth = (nextMonth - firstOfMonth).Days;
                            data = new float[daysInMonth];
                            var (ordersMonth, _) = await orderService.GetByDateRangeAsync(firstOfMonth, nextMonth);
                            foreach (var order in ordersMonth)
                            {
                                int dayIndex = ((order.CreatedAt ?? DateTime.MinValue).Date - firstOfMonth).Days;
                                if (dayIndex >= 0 && dayIndex < daysInMonth)
                                    data[dayIndex] += order.TotalPrice ?? 0f;
                            }
                            break;

                        default:
                            data = Array.Empty<float>();
                            break;
                    }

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

                case ReportCategory.Profit:
                    Series = new ISeries[]
                    {
                        new LineSeries<int> { Values = new int[] { 2, 5, 7 }, Name = "Branch A" },
                        new LineSeries<int> { Values = new int[] { 3, 6, 4 }, Name = "Branch B" }
                    };
                    break;

                default:
                    Series = Array.Empty<ISeries>();
                    break;
            }

            OnPropertyChanged(nameof(Series));
        }

        public enum ReportCategory
        {
            TotalRevenue,
            Profit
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
