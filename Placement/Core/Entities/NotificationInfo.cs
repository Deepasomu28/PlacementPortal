using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class NotificationInfo : Common
    {
        public Int64 Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; }
        public Int64 ReferenceId { get; set; }
        public string EntityType { get; set; }
        public bool IsRead { get; set; }
        public Int64 LowStockAlertThreshold { get; set; }
        public Int64 ProductId { get; set; }
        public string BrandName { get; set; }
        public string ProductName { get; set; }
        public string CombinationName { get; set; }
        public Int64 Quantity { get; set; }
        public DateTime ExpiredDate { get; set; }
        public Int64 IsExpired { get; set; }
        public Int64 DaysToExpiry { get; set; }
        public string UserType { get; set; }
        public Int64 UserId { get; set; }




    }
}