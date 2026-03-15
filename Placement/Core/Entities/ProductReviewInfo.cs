using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class ProductReviewInfo : Common
    {
        public Int64 PharmacyId { get; set; }
        public Int64 ProductId { get; set; }
        public Decimal Rating { get; set; }
        public Int64 TotalReviews { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }


    }
}
