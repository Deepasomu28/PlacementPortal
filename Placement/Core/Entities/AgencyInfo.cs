using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class AgencyInfo : Common
    {
        public Int64 Id { get; set; }
        public string UserName { get; set; }
        public string CompanyName { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public Decimal Rating { get; set; }
        public Int64 ProductCount { get; set; }
        public Int64 IsJoined { get; set; }
        public string LicenseNumber { get; set; }
        public string LicenseImage { get; set; }
        public AttachmentInfo LicenseImageData { get; set; }
        public bool IsActive { get; set; }
        public string RelationStatus { get; set; }
        public string Address { get; set; }
        public Int64 TotalProducts { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }
        public string ContactNumber { get; set; }
        public Int64 PharmacyId { get; set; }
        public Int64 ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string Category { get; set; }
        public AttachmentInfo ProductImageData { get; set; }
        public bool WishList { get; set; }
        public Int64 TotalReviews { get; set; }
        public Decimal DiscountedPrice { get; set; }
        public Int64 DiscountId { get; set; }
        public Decimal OriginalPrice { get; set; }
        public string DiscountType { get; set; }
        public Decimal ActualPrice { get; set; }
        public Decimal DiscountPercentage { get; set; }
        public Int64 DiscountAmount { get; set; }
        public Decimal MRP { get; set; }
        public string Manufacturer { get; set; }
        public string Products { get; set; }
        public string BrandName { get; set; }
        public string CombinationName { get; set; }
        public Int64 AgencyId { get; set; }
        public string Note { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string PreviousStatus { get; set; }
        public string NewStatus { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime LeftAt { get; set; }

        public int TotalPharmacies { get; set; }
        public int PharmacyRequests { get; set; }
        public int PendingOrders { get; set; }
        public int DeliveredOrders { get; set; }

        public decimal TotalPayments { get; set; }
        public decimal CompletedPayments { get; set; }
        public decimal PendingPayments { get; set; }

        public int DailyOrders { get; set; }
        public int MonthlyOrders { get; set; }
        public int YearlyOrders { get; set; }
        public Int64 UserId { get; set; }
        public AttachmentInfo ProfilePicData { get; set; }
        public string ProfilePic { get; set; }

        public List<ProductInfo> ProductList { get; set; }
        public bool IsReadyToSale { get; set; }
        public bool IsOnCart { get; set; }

        public string ContactPersonName { get; set; }
        public string SupportEmail { get; set; }
        public string SupportContactNo { get; set; }
        public string Logo { get; set; }
        public AttachmentInfo LogoData { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }

    }
}
