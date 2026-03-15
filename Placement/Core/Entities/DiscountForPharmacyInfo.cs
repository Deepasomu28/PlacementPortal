using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class DiscountForPharmacyInfo: Common
    {
        public Int64 Id { get; set; }
        public Int64 DiscountId { get; set; }
        public Int64 PharmacyId { get; set; }
        public string PharmacyName { get; set; }
      
    }
}
