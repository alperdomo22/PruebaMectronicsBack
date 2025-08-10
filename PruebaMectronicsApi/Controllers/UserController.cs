using Application.DTOs.Request;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PruebaMectronicsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        public readonly IUserService UserService;

        public UserController(IUserService userService)
        {
            UserService = userService;
        }

        /// <summary>
        /// Servicio encargado de consultar todos los usuarios
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await UserService.GetAll());
        }

        /// <summary>
        /// Servicio encargado de registrar un nuevo usuario
        /// </summary>
        /// <param name="newUser">Objeto con propiedades a registrar del nuevo usuario</param>
        /// <returns></returns>
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] UserRequestDto newUser)
        {
            return Ok(await UserService.Add(newUser));
        }

        /// <summary>
        /// Servicio encargado de actualizar la información de los usuarios
        /// </summary>
        /// <param name="id">Id del usuario del que se desea actualizar la información</param>
        /// <param name="updateUser">Objeto con propiedades a actualizar del usuario</param>
        /// <returns></returns>
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserRequestDto updateUser)
        {
            return Ok(await UserService.Update(id, updateUser));
        }

        /// <summary>
        /// Servicio encargado de eliminar un usuario
        /// </summary>
        /// <param name="id">Id del usuario del que se desea eliminar</param>
        /// <returns></returns>
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await UserService.Delete(id));
        }

        /// <summary>
        /// Servicio encargado de actualizar la contraseña de un usuario
        /// </summary>
        /// <param name="loginProperties">Objeto con correo y contraseña para actualizar</param>
        /// <returns></returns>
        [HttpPost("UpdateNewPassword")]
        public async Task<IActionResult> UpdateNewPassword(LoginRequestDto loginProperties)
        {
            return Ok(await UserService.UpdateNewPassword(loginProperties));
        }
    }
}
