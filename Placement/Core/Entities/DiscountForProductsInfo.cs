using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class DiscountForProductsInfo : Common
    {
        public Int64 Id { get; set; }
        public Int64 DiscountId { get; set; }
        public Int64 ProductId { get; set; }
        public string ProductName { get; set; }
        public string DosageForm { get; set; }
        public string BrandName { get; set; }
        public string CombinationName { get; set; }
        public string Strength { get; set; }


    }
}

