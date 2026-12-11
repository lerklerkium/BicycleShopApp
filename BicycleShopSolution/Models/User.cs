using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    /// <summary>
    /// Сущность пользователя системы.
    /// </summary>
    [Table("User")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string UserSurname { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string UserPatronymic { get; set; } = null!;

        public string UserLogin { get; set; } = null!;

        public string UserPassword { get; set; } = null!;

        public int UserRoleId { get; set; }

        [ForeignKey(nameof(UserRoleId))]
        public virtual Role Role { get; set; } = null!;

        /// <summary>
        /// Возвращает ФИО пользователя.
        /// </summary>
        [NotMapped]
        public string FullName => $"{UserSurname} {UserName} {UserPatronymic}";
    }
}