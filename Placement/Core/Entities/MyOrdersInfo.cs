using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class MyOrdersInfo : Common
    {
        public Int64 Id { get; set; }
        public string OrderStatus { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public int TotalItems { get; set; }
        public Decimal TotalAmount { get; set; }
        public Decimal DiscountAmount { get; set; }
        public Decimal ShippingCharge { get; set; }
        public string Address { get; set; }
        public DateTime OrderPlacedAt { get; set; }
        public DateTime DeliveredAt { get; set; }
        public Int64 OrderId { get; set; }
        public Int64 ProductId { get; set; }
        public Decimal OriginalPrice { get; set; }
        public Int64 TotalReviews { get; set; }
        public string DiscountType { get; set; }
        public Decimal ActualPrice { get; set; }
        public Decimal DiscountPercentage { get; set; }
        public Decimal Rating { get; set; }
        public Decimal DiscountedPrice { get; set; }
        public string Comment { get; set; }
        public string BrandName { get; set; }
        public string ProductName { get; set; }
        public string CombinationName { get; set; }
        public string DosageForm { get; set; }
        public string ProductImage { get; set; }
        public AttachmentInfo ProductImageData { get; set; }
        public Int64 Quantity { get; set; }
        public Int64 ItemQuantity { get; set; }
        public List<MyOrdersInfo> MyOrdersList { get; set; }
        public List<ProductInfo> ItemsList { get; set; }
        public Int64 AgencyId { get; set; }
        public string AgencyName { get; set; }
        public string Items { get; set; }
        public Int64 DiscountId { get; set; }
        public string DiscountName { get; set; }
        public Int64 PharmacyId { get; set; }
        public string PharmacyName { get; set; }
        public string Products { get; set; }
        public string Agency { get; set; }
        public string OrderedBy { get; set; }
        public Int64 OrderCartId { get; set; }
        public string LicenseImage { get; set; }
        public string Note { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string DisplayDate { get; set; }
        public Decimal Discount { get; set; }
        public Decimal Price { get; set; }
        public Decimal GrandTotal { get; set; }
        public string OwnerName { get; set; }


    }
}
