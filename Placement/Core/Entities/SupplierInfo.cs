using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class SupplierInfo:Common
    {
         public string CompanyName { get; set; }
        public Int64 Id { get; set; }
        public Int64 SupplierId { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string PaymentType { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string AlternativePhoneNumber { get; set; }

    }
}
