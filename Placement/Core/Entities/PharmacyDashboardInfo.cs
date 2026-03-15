using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class PharmacyDashboardInfo : Common
    {
        public Int64 PharmacyId { get; set; }
        public int JoinedAgencies { get; set; }
        public int RequestedAgencies { get; set; }
        public int PendingOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int NotificationCount { get; set; }
        public List<ProductInfo> ProductList { get; set; } = new List<ProductInfo>();
        public List<PharmacyInfo> Address { get; set; } = new List<PharmacyInfo>();



    }
}
