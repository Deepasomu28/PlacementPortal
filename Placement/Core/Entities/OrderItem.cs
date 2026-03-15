using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class OrderItem
    {
        public Int64 ProductId { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal GST { get; set; }
        public decimal GrandTotal { get; set; }
        public string BrandName { get; set; }
        public string ProductName { get; set; }
        public string CombinationName { get; set; }
        public string Strength { get; set; }
    }
}

