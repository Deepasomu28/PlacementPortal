using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class OrderCartInfo : Common
    {
        public Int64 Id { get; set; }
        public Int64 PharmacyId { get; set; }
        public string Currency { get; set; }
        public string PharmacyName { get; set; }
        public string Agencies { get; set; }
        public string Summary { get; set; }
        public Int64 AgencyId { get; set; }
        public string AgencyName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public Int64 CartItemId { get; set; }
        public Int64 ProductId { get; set; }
        public string BrandName { get; set; }
        public string CombinationName { get; set; }
        public string ProductImage { get; set; }
        public AttachmentInfo ProductImageData { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public Decimal OriginalPrice { get; set; }
        public string DiscountType { get; set; }
        public Decimal ActualPrice { get; set; }
        public Decimal DiscountPercentage { get; set; }
        public Decimal Rating { get; set; }
        public Int64 TotalReviews { get; set; }
        public int Quantity { get; set; }
        public Decimal TaxPercent { get; set; }
        public Decimal TaxAmount { get; set; }
        public Decimal TotalWithoutTax { get; set; }
        public Decimal Total { get; set; }
        public Decimal TotalWithTax { get; set; }
        public int Available { get; set; }
        public Decimal SubTotal { get; set; }
        public Decimal Discount { get; set; }
        public Decimal TaxTotal { get; set; }
        public Decimal ShippingTotal { get; set; }
        public Decimal GrandTotal { get; set; }
        public int TotalItems { get; set; }
        public Decimal Tax { get; set; }
        public Int64 AdressId { get; set; }
        public Int64 DiscountId { get; set; }
        public Int64 StockId { get; set; }
        public Int64 CheckoutId { get; set; }
        public string DiscountName { get; set; }
        public Decimal Price { get; set; }
        public Decimal DeliveryCharge { get; set; }
        public string Status { get; set; }
        public Decimal ShippingCharge { get; set; }
        public string Orders { get; set; }
        public Int64 CartId { get; set; }
        public string Products { get; set; }
        public string PaymentMethod { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }


    }
}
