using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    /// <summary>
    /// Сущность роли пользователя.
    /// </summary>
    [Table("Role")]
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        public string RoleName { get; set; } = null!;
    }
}