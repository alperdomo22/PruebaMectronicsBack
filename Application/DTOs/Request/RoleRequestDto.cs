using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request
{
    public class RoleRequestDto
    {
        /// <summary>
        /// Nombre del rol
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
