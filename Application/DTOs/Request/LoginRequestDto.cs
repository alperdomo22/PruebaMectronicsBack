using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request
{
    public class LoginRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
