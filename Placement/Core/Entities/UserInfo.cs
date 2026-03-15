using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class UserInfo : Common
    {
        public Int64 Id { get; set; }
        public string OTP { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsLocked { get; set; }
        public Int64 RoleId { get; set; }
        public int UnreadNotificationCount { get; set; }
        public string Phone { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string ProfilePic { get; set; }
        public string EmployeeId { get; set; }
        public DateTime LastLoginDate { get; set; }
        public AttachmentInfo ProfilePicData { get; set; }
        public string PermissionList { get; set; }
        public DashboardInfo Summary { get; set; }
        public List<ProductInfo> ProductDetails { get; set; }
        public List<OrderInfo> LastOrders { get; set; }
        public List<MonthlySalesInfo> SalesByMonth { get; set; }
        public List<StockInfo> lowstockDetails { get; set; }
        public List<RoleInfo> RoleList { get; set; }
        public string DisplayName { get; set; }
        public string LoginType { get; set; }
        public string Address { get; set; }

    }
}
