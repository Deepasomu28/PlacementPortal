using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class WishListInfo : Common
    {
        public Int64 Id { get; set; }
        public Int64 PharmacyId { get; set; }
        public Int64 ProductId { get; set; }
        public Int64 AgencyId { get; set; }
        public Int64 WishListId { get; set; }
        public string BrandName { get; set; }
        public string ProductName { get; set; }
        public string CombinationName { get; set; }
        public DateTime AddedAt { get; set; }
        public string Strength { get; set; }
        public string ProductImage { get; set; }
        public AttachmentInfo ProductImageData { get; set; }
        public bool WishList { get; set; }
        public Int64 TotalReviews { get; set; }
        public Decimal OriginalPrice { get; set; }
        public string DiscountType { get; set; }
        public Decimal ActualPrice { get; set; }
        public Decimal DiscountPercentage { get; set; }
        public Decimal Rating { get; set; }
        public Int64 IsInCart { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public string UOM { get; set; }
        public Int64 QuantityPerUnit { get; set; }
        public Int64 Quantity { get; set; }




    }
}

