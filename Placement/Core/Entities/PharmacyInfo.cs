using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class PharmacyInfo : Common
    {
        public Int64 Id { get; set; }
        public string PharmacyName { get; set; }
        public string OwnerName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ContactNumber { get; set; }
        public string DrugLicense { get; set; }
        public AttachmentInfo DrugLicenseData { get; set; }
        public string DisplayName { get; set; }
        public string LoginType { get; set; }
        public string AgencyName { get; set; }
        public string LicenseNumber { get; set; }
        public string LicenseImage { get; set; }
        public AttachmentInfo LicenseImageData { get; set; }
        public Int64 PharmacyId { get; set; }
        public Int64 AgencyId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public string AddressType { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public AttachmentInfo ProfilePicData { get; set; }
        public string ProfilePic { get; set; }
        public bool IsDefault { get; set; }
        public DateTime JoinedOn { get; set; }
        public int TotalOrders { get; set; }
        public int MonthlyTotalOrders { get; set; }
        public string CompanyName { get; set; }
        public string ContactPersonName { get; set; }
        public string SupportEmail { get; set; }
        public string SupportContactNo { get; set; }
        public string Logo { get; set; }
        public AttachmentInfo LogoData { get; set; }
        public string GSTNumber { get; set; }
        public AttachmentInfo ProfileImageData { get; set; }
        public string ProfileImage { get; set; }




    }
}
