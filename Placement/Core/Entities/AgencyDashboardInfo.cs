using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class AgencyDashboardInfo : Common
    {
        public Int64 AgencyId { get; set; }
        public int TotalPharmacies { get; set; }
        public int PharmacyRequests { get; set; }
        public int PendingOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public Int64 JoinId { get; set; }
        public Int64 PharmacyId { get; set; }
        public string PharmacyName { get; set; }
        public string OwnerName { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string DrugLicense { get; set; }
        public AttachmentInfo DrugLicenseData { get; set; }
        public string? JoinedOn { get; set; }
        public string JoinStatus { get; set; }
        public int TotalProducts { get; set; }
        public int DisabledProducts { get; set; }
        public int OutOfStock { get; set; }
        public int LowStock { get; set; }
        public int InStock { get; set; }
        public int TotalOrders { get; set; }
        public int MonthlyTotalOrders { get; set; }
        public int NotificationCount { get; set; }
        public string Address { get; set; }
        public string AddressType { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string AgencyName { get; set; }


    }
}
