using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class DashboardInfo : Common
    {
        public int PendingOrderCount { get; set; }
        public int LowStockProductCount { get; set; }
        public int ExpiringSoonCount { get; set; }
        public decimal GrossSalesRevenue { get; set; }
        public decimal NetSalesRevenue { get; set; }
        public decimal Discounts { get; set; }
        public decimal DailySales { get; set; }
        public decimal MonthlySales { get; set; }
        public decimal YearlySales { get; set; }
    }
}
