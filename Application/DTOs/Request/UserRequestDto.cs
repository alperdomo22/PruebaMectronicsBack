using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request
{
    public class UserRequestDto
    {
        /// <summary>
        /// Nombre del usuario
        /// </summary>
        [Required]
        public string FirstName { get; set; }
        /// <summary>
        /// Apellido del usuario
        /// </summary>
        [Required]
        public string LastName { get; set; }
        /// <summary>
        /// Correo electrónico del usuario
        /// </summary>
        [Required]
        public string Email { get; set; }
        /// <summary>
        /// Id del rol asignado al usuario
        /// </summary>
        public int? RoleId { get; set; }
    }
}
