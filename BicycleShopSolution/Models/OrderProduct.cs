using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    /// <summary>
    /// Состав заказа.
    /// </summary>
    [Table("OrderProduct")]
    public class OrderProduct
    {
        public int OrderId { get; set; }

        [StringLength(100)]
        public string ProductArticleNumber { get; set; } = null!;

        public int Quantity { get; set; }

        [ForeignKey(nameof(OrderId))]
        public virtual Order Order { get; set; } = null!;

        [ForeignKey(nameof(ProductArticleNumber))]
        public virtual Product Product { get; set; } = null!;
    }
}