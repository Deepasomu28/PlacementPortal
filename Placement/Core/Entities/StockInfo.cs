using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Core.Entities
{
    public class StockInfo : Common
    {

        public Int64 Id { get; set; }
        public Int64 ProductId { get; set; }
        public Int64 SupplierId { get; set; }
        public string BatchNumber { get; set; }
        public string UOM { get; set; }
        public Int64 Quantity { get; set; } 
        public Int64 ItemQuantity { get; set; }
        public string WayofSale { get; set; }
        public string Location { get; set; }
        public DateTime MFD { get; set; }
        public DateTime ExpiredDate { get; set; }
        public Int64 IsExpired { get; set; }
        public Int64 DaysToExpiry { get; set; }
        public string Description { get; set; }
        public string BrandName { get; set; }
        public string CombinationName { get; set; }
        public string SupplierName { get; set; }
        public string ExpiryStatus { get; set; }
        public Decimal PurchaseRate { get; set; }
        public Decimal RetailPrice { get; set; }
        public Decimal MRP { get; set; }
        public string Product { get; set; }
        public string Category { get; set; }
        public string CurrentStock { get; set; }
        public string Status { get; set; }
        public string LastUpdated { get; set; }
        public string TherapeuticArea { get; set; }
        public string ProductName { get; set; }
        public string CompanyName { get; set; }
        public bool IsReadyToSale { get; set; }
        public List<ProductInfo> ProductList { get; set; }
        public List<SupplierInfo> SupplierList { get; set; }
        public Int64 TotalQuantity { get; set; }

    }
}
