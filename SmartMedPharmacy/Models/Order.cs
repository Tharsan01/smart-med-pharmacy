using System;
using System.Collections.Generic;

namespace SmartMedPharmacy.Models
{
    public class Order
    {
        public const string StatusPending = "Pending";
        public const string StatusReady = "Ready for Pickup";
        public const string StatusDelivered = "Delivered";

        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string PrescriptionFilePath { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
            Status = StatusPending;
        }
    }
}
