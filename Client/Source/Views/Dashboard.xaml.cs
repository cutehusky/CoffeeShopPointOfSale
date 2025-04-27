using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class Dashboard : Page
    {
        public List<DashboardView> DashboardViews { get; set; }

        public Dashboard()
        {
            this.InitializeComponent();

            DashboardViews = new List<DashboardView>
            {
                new DashboardView
                {
                    Icon = "\uEADF",
                    Title = "Bán hàng",
                    Description = "Gồm Menu và Bán hàng. Chủ shop có thể tạo hóa đơn mới. Đồng thời khách hàng có thể xem chi tiết Menu của quán tại đây.",
                    TargetPage = typeof(Menu),
                },
                new DashboardView
                {
                    Icon = "\uEC5B",
                    Title = "Hoá đơn và đơn hàng",
                    Description = "Manage your products and inventory",
                    TargetPage = typeof(OrderManagement)
                },
                new DashboardView
                {
                    Icon = "\uEC5B",
                    Title = "Quản lý sản phẩm",
                    Description = "Chủ shop có thể quản lý các sản phẩm đang tồn tại trong cửa hàng tại đây.",
                    TargetPage = typeof(ProductManagement)
                },
                new DashboardView
                {
                    Icon = "\uEC7A",
                    Title = "Thiết bị",
                    Description = "Chủ shop có thể quản lý các thiết bị trong hệ thống tại đây. Các thiết bị cơ sở vật chất hoặc phục vụ chế biến.",
                    TargetPage = typeof(DeviceManagement)
                },
                new DashboardView
                {
                    Icon = "\uF133",
                    Title = "Tồn kho",
                    Description = "Chủ shop có thể quản lý các nguyên liệu trong kho ngay tại đây.",
                    TargetPage = typeof(IngredientManagement)
                },
                new DashboardView
                {
                    Icon = "\uE728",
                    Title = "Khuyến mãi",
                    Description = "Chủ shop có thế quản lý các chương trình khuyến mãi hoặc các voucher giảm giá ngay tại đây.",
                    TargetPage = typeof(SalesPromotionManagement)
                },
                new DashboardView
                {
                    Icon = "\uE9F9",
                    Title = "Báo cáo",
                    Description = "Chủ shop có thể theo dõi quá trình bán hàng các như các thống kê liên quan tại đây.",
                    TargetPage = typeof(RevenueReportPage)
                },
                new DashboardView
                {
                    Icon = "\uE773",
                    Title = "Tìm kiếm bằng LLM",
                    Description = "Chủ shop có thể tìm kiếm các thông tin liên quan trong cửa hàng tại đây.",
                    TargetPage = typeof(LLMSearchPage)
                },
            };
        }

        private void DashboardGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var clickedItem = e.ClickedItem as DashboardView;
            if (clickedItem?.TargetPage != null)
            {
                Frame.Navigate(clickedItem.TargetPage);
            }
        }
    }
    public class DashboardView
    {
        public string Icon { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public Type TargetPage { get; set; }
    }
}
