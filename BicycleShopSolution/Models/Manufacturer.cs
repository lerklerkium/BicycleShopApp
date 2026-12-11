using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    [Table("Manufacturer")]
    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }

        public string ManufacturerName { get; set; } = null!;
    }
}