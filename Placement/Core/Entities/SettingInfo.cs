using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class SettingInfo : Common
    {
        public Int64 Id { get; set; }
        public string CompanyName { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactEmail { get; set; }
        public string ContactNo { get; set; }
        public string SupportEmail { get; set; }
        public string SupportContactNo { get; set; }
        public string Logo { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public AttachmentInfo LogoData { get; set; }
        public Decimal Rating { get; set; }
        public int IsJoined { get; set; }
        public string LicenseNumber { get; set; }
        public string LicenseImage { get; set; }
        public AttachmentInfo LicenseImageData { get; set; }
        public string GSTNumber { get; set; }
        public string CurrencyType { get; set; }
        public bool IsAdmin { get; set; }


    }
}

