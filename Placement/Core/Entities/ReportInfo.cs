using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class ReportInfo:Common
    {
        public string ReportType { get; set; }
        public string DateRangeType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public ReportInfo Summary { get; set; }
        public List<StockInfo> InventoryReport { get; set; }
        public List<ProductInfo> ProductsReport { get; set; }
        public List<OrderInfo> OrdersReport { get; set; }
        public List<StockInfo> ProductExpiryReport { get; set; }
        public List<ProductInfo> MostSellingProductsReport { get; set; }
        public List<ProductInfo> LowSellingProductsReport { get; set; }
        public string ActionType { get; set; }
    }
}
