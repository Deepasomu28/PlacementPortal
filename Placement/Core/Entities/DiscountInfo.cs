using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class DiscountInfo : Common
    {
        public Int64 Id { get; set; }
        public string DiscountName { get; set; }
        public string DiscountCode { get; set; }
        public string DiscountType { get; set; }
        public DateTime StartDate {  get; set; }
        public DateTime EndDate { get; set; }
        public string DiscountFor { get; set; }
        public Decimal DiscountAmount {  get; set; }
        public Int64 DiscountId { get; set; }
        public Int64 ProductId { get; set; }
        public string ProductName { get; set; }
        public List<DiscountForProductsInfo> Products { get; set; }
        public string DosageForm { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public List<DiscountForPharmacyInfo> Pharmacy { get; set; }
        public bool IsActive { get; set; }


    }
}
