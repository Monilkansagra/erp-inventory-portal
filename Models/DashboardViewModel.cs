using Microsoft.AspNetCore.Mvc.Rendering;


namespace API_CONSUME.Models
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int NewUsers { get; set; }
        public int TotalSales { get; set; }
        public double Performance { get; set; }

        public List<ChartData> SalesValue { get; set; } = new();
        public List<ChartData> TotalOrders { get; set; } = new();
    }

    public class ChartData
    {
        public string Label { get; set; }
        public double Value { get; set; }
    }

}