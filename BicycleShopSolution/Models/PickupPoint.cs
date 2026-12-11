using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    [Table("PickupPoint")]
    public class PickupPoint
    {
        [Key]
        public int PickupPointId { get; set; }

        public string PickupPointAddress { get; set; } = null!;
    }
}