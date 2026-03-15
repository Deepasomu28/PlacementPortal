using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class ProductInfo : Common
    {
        public int ProductId { get; set; }
        public string BrandName { get; set; }
        public string ProductName { get; set; }
        public string CombinationName { get; set; }
        public string TherapeuticArea { get; set; }
        public string SKU { get; set; }
        public string DosageForm { get; set; }
        public string Strength { get; set; }
        public Int64 LowStockAlertThreshold { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public int TotalQuantitySold { get; set; }
        public string Product { get; set; }
        public string Category { get; set; }
        public string UnitsSold { get; set; }
        public string Revenue { get; set; }
        public string Trend { get; set; }
        public Int64 Id { get; set; }
        public string ProductImage { get; set; }
        public Decimal Amount { get; set; }
        public AttachmentInfo ProductImageData { get; set; }
        public bool WishList { get; set; }
        public Int64 TotalReviews { get; set; }
        public Decimal DiscountedPrice { get; set; }
        public Decimal Rating { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string Manufacturer { get; set; }
        public string CompanyName { get; set; }
        public string AgencyLicenseImage { get; set; }
        public Decimal OriginalPrice { get; set; }
        public string DiscountType { get; set; }
        public Decimal ActualPrice { get; set; }
        public Decimal DiscountPercentage { get; set; }
        public Int64 Stock {  get; set; }
        public Int64 DiscountAmount { get; set; }
        public string PharmacyName { get; set; }
        public Int64 ReviewId { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }
        public string Reviews { get; set; }
        public Int64 PharmacyId { get; set; }
        public Int64 AgencyId { get; set; }
        public int TotalCount { get; set; }
        public bool IsReadyToSale { get; set; }
        public bool IsOnCart { get; set; }
        public string UOM { get; set; }
        public Int64 Quantity { get; set; }
        public Int64 ItemQuantity { get; set; }
        public Int64 QuantityPerUnit { get; set; }
        public string WayofSale { get; set; }
        public DateTime MFD { get; set; }
        public DateTime ExpiredDate { get; set; }
        public Decimal PurchaseRate { get; set; }
        public Decimal RetailPrice { get; set; }
        public Decimal MRP { get; set; }
        public Int64 TotalQuantity { get; set; }
        public Int64 TotalDistributed { get; set; }
        public Int64 TotalRevenue { get; set; }
        public string BatchNumber { get; set; }





    }
}
