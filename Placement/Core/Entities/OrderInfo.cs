using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class OrderInfo : Common
    {
        public Int64 Id { get; set; }
        public Int64 ProductId { get; set; }
        public string DeliveryStatus { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public string PrescriptionStatus { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public Decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
     //   public DateTime PaymentDate { get; set; }
        public string DeliveryType { get; set; }
        public string PaymentType { get; set; }
        public string DeliveryPerson { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string DeliveryProof { get; set; }
        public AttachmentInfo DeliveryProofData { get; set; }

        public string ItemsJson { get; set; }
        public string Prescription { get; set; }
        public AttachmentInfo PrescriptionData { get; set; }
        public string Notes { get; set; }
        public List<OrderItem> Items { get; set; }
        public List<StockInfo> ProductList { get; set; }
        public int IsConfirm { get; set; }
        public string ConfirmStatus { get; set; }

        public string ProductName { get; set; }

    }
}
