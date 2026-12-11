using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    [Table("OrderStatus")]
    public class OrderStatus
    {
        [Key]
        public int StatusId { get; set; }

        public string StatusName { get; set; } = null!;
    }
}