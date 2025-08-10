using Application.DTOs.Request;
using Application.Services;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PruebaMectronicsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController: ControllerBase
    {
        public readonly ILoginService LoginService;

        public LoginController(ILoginService loginService)
        {
            LoginService = loginService;
        }

        /// <summary>
        /// Servicio encargado de verificar las credenciales de inicio de sesión
        /// </summary>
        /// <param name="loginProperties">Objeto con propiedades para validación de inicio de sesión</param>
        /// <returns></returns>
        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] LoginRequestDto loginProperties)
        {
            return Ok(await LoginService.Authenticate(loginProperties));
        }
    }
}
