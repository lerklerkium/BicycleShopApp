using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    /// <summary>
    /// Сущность заказа.
    /// </summary>
    [Table("Order")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime OrderDeliveryDate { get; set; }

        public int OrderPickupPointId { get; set; }

        public int? OrderUserId { get; set; }

        public int OrderReceiveCode { get; set; }

        public int OrderStatusId { get; set; }

        [ForeignKey(nameof(OrderPickupPointId))]
        public virtual PickupPoint PickupPoint { get; set; } = null!;

        [ForeignKey(nameof(OrderUserId))]
        public virtual User? User { get; set; }

        [ForeignKey(nameof(OrderStatusId))]
        public virtual OrderStatus OrderStatus { get; set; } = null!;

        public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
    }
}