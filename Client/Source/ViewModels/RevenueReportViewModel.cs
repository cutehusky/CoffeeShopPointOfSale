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
                new DisplayItem<ReportCategory>(ReportCategory.Expenses, "Chi phí"),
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
                    new DisplayItem<TimeRange>(TimeRange.Daily, "Trong ngày"),
                    new DisplayItem<TimeRange>(TimeRange.Weekly, "Trong tuần"),
                    new DisplayItem<TimeRange>(TimeRange.Monthly, "Trong tháng")
                },
                ReportCategory.Expenses => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Quarterly, "Tronng quý"),
                    new DisplayItem<TimeRange>(TimeRange.Yearly, "Trong năm")
                },
                ReportCategory.Profit => new List<DisplayItem<TimeRange>>
                {
                    new DisplayItem<TimeRange>(TimeRange.Quarterly, "Tronng quý"),
                    new DisplayItem<TimeRange>(TimeRange.Yearly, "Trong năm")
                },
                _ => throw new ArgumentOutOfRangeException(nameof(category), category, null)
            };
        }
        private async void LoadChartForCategory(ReportCategory category)
        {
            var timeRange = SelectedTimeRange?.Value ?? TimeRange.Daily;
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var invoiceService = ServicesProvider.GetService<IInvoiceService>()!;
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

                            if (ordersToday != null)
                            {
                                foreach (var order in ordersToday)
                                {
                                    int hour = (order.CreatedAt ?? DateTime.MinValue).Hour;
                                    data[hour] += order.TotalPrice ?? 0f;
                                }
                            }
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
                            break;

                        default:
                            data = Array.Empty<float>();
                            break;
                    }

                    Series = new ISeries[]
                    {
                        new ColumnSeries<float>
                        {
                            Values = data ?? [],
                            Padding = 0,
                            MaxBarWidth = float.MaxValue
                        }
                    };
                    break;

                case ReportCategory.Expenses:
                    switch(timeRange)
                    {
                        case TimeRange.Quarterly:
                            {
                                data = new float[4]; // One for each quarter: Q1, Q2, Q3, Q4
                                var firstOfYear = new DateTime(DateTime.Today.Year, 1, 1);
                                var nextYear = firstOfYear.AddYears(1);

                                var (invoiceQuarter, _) = await invoiceService.GetByDateRangeAsync(firstOfYear, nextYear);

                                if (invoiceQuarter != null)
                                {
                                    foreach (var invoice in invoiceQuarter)
                                    {
                                        var created = invoice.Timestamp ?? DateTime.MinValue;
                                        int quarterIndex = (created.Month - 1) / 3; // 0 for Q1, 1 for Q2, etc.
                                        if (quarterIndex >= 0 && quarterIndex < 4)
                                            data[quarterIndex] += invoice.ExpenseAmount ?? 0f;
                                    }
                                }
                                break;
                            }

                        case TimeRange.Yearly:
                            {
                                data = new float[12]; // One for each month
                                var firstOfYear = new DateTime(DateTime.Today.Year, 1, 1);
                                var nextYear = firstOfYear.AddYears(1);

                                var (invoiceQuarter, _) = await invoiceService.GetByDateRangeAsync(firstOfYear, nextYear);

                                if (invoiceQuarter != null)
                                {
                                    foreach (var invoice in invoiceQuarter)
                                    {
                                        var created = invoice.Timestamp ?? DateTime.MinValue;
                                        int monthIndex = created.Month - 1; // 0 for Jan, 1 for Feb, etc.
                                        if (monthIndex >= 0 && monthIndex < 12)
                                            data[monthIndex] += invoice.ExpenseAmount ?? 0f;
                                    }
                                }
                                break;
                            }
                        default:
                            data = Array.Empty<float>();
                            break;
                    }

                    Series = new ISeries[]
                    {
                        new ColumnSeries<float>
                        {
                            Values = data ?? [],
                            Padding = 0,
                            MaxBarWidth = float.MaxValue
                        }
                    };
                    break;

                case ReportCategory.Profit:
                    switch (timeRange)
                    {
                        case TimeRange.Quarterly:
                            {
                                data = new float[4]; // One for each quarter: Q1, Q2, Q3, Q4
                                var firstOfYear = new DateTime(DateTime.Today.Year, 1, 1);
                                var nextYear = firstOfYear.AddYears(1);

                                var (ordersQuarter, _) = await orderService.GetByDateRangeAsync(firstOfYear, nextYear);
                                var (invoiceQuarter, _) = await invoiceService.GetByDateRangeAsync(firstOfYear, nextYear);

                                if (ordersQuarter != null)
                                {
                                    foreach (var order in ordersQuarter)
                                    {
                                        var created = order.CreatedAt ?? DateTime.MinValue;
                                        int quarterIndex = (created.Month - 1) / 3; // 0 for Q1, 1 for Q2, etc.
                                        if (quarterIndex >= 0 && quarterIndex < 4)
                                            data[quarterIndex] += order.TotalPrice ?? 0f;
                                    }
                                }

                                if (invoiceQuarter != null)
                                {
                                    foreach (var invoice in invoiceQuarter)
                                    {
                                        var created = invoice.Timestamp ?? DateTime.MinValue;
                                        int quarterIndex = (created.Month - 1) / 3; // 0 for Q1, 1 for Q2, etc.
                                        if (quarterIndex >= 0 && quarterIndex < 4)
                                            data[quarterIndex] -= invoice.ExpenseAmount ?? 0f;
                                    }
                                }
                                break;
                            }

                        case TimeRange.Yearly:
                            {
                                data = new float[12]; // One for each month
                                var firstOfYear = new DateTime(DateTime.Today.Year, 1, 1);
                                var nextYear = firstOfYear.AddYears(1);

                                var (ordersYear, _) = await orderService.GetByDateRangeAsync(firstOfYear, nextYear);
                                var (invoiceQuarter, _) = await invoiceService.GetByDateRangeAsync(firstOfYear, nextYear);

                                if (ordersYear != null)
                                {
                                    foreach (var order in ordersYear)
                                    {
                                        var created = order.CreatedAt ?? DateTime.MinValue;
                                        int monthIndex = created.Month - 1; // 0 for Jan, 1 for Feb, etc.
                                        if (monthIndex >= 0 && monthIndex < 12)
                                            data[monthIndex] += order.TotalPrice ?? 0f;
                                    }
                                }

                                if (invoiceQuarter != null)
                                {
                                    foreach (var invoice in invoiceQuarter)
                                    {
                                        var created = invoice.Timestamp ?? DateTime.MinValue;
                                        int monthIndex = created.Month - 1; // 0 for Jan, 1 for Feb, etc.
                                        if (monthIndex >= 0 && monthIndex < 12)
                                            data[monthIndex] -= invoice.ExpenseAmount ?? 0f;
                                    }
                                }
                                break;
                            }

                        default:
                            data = Array.Empty<float>();
                            break;
                    }

                    Series = new ISeries[]
                    {
                        new ColumnSeries<float>
                        {
                            Values = data ?? [],
                            Padding = 0,
                            MaxBarWidth = float.MaxValue
                        }
                    };
                    break;

                default:
                    Series = new ISeries[]
                    {
                        new ColumnSeries<float>
                        {
                            Values = [],
                            Padding = 0,
                            MaxBarWidth = float.MaxValue
                        }
                    };
                    break;
            }

            OnPropertyChanged(nameof(Series));
        }

        public enum ReportCategory
        {
            TotalRevenue,
            Expenses,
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
