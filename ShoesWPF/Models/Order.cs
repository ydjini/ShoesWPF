using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ShoesWPF.Models
{
    public class Order
    {
        public string Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime DeliveryDate { get; set; }

        public int DeliveryPointId { get; set; }
        public DeliveryPoint? DeliveryPoint { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
        public string RecieveCode { get; set; }

        public int OrderStatusId { get; set; }
        public OrderStatus? OrderStatus { get; set; }
    }
}
