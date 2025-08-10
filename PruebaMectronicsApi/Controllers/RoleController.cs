using Application.DTOs.Request;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PruebaMectronicsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoleController: ControllerBase
    {
        public readonly IRoleService RoleService;

        public RoleController(IRoleService roleService)
        {
            RoleService = roleService;
        }

        /// <summary>
        /// Servicio encargado de consultar todos los roles
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await RoleService.GetAll());
        }

        /// <summary>
        /// Servicio encargado de registrar un nuevo rol
        /// </summary>
        /// <param name="newRole">Objeto con propiedades a registrar del nuevo rol</param>
        /// <returns></returns>
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] RoleRequestDto newRole)
        {
            return Ok(await RoleService.Add(newRole));
        }

        /// <summary>
        /// Servicio encargado de actualizar la información de los roles
        /// </summary>
        /// <param name="id">Id del rol del que se desea actualizar la información</param>
        /// <param name="updateRole">Objeto con propiedades a actualizar del rol</param>
        /// <returns></returns>
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RoleRequestDto updateRole)
        {
            return Ok(await RoleService.Update(id, updateRole));
        }

        /// <summary>
        /// Servicio encargado de eliminar un rol
        /// </summary>
        /// <param name="id">Id del rol del que se desea eliminar</param>
        /// <returns></returns>
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await RoleService.Delete(id));
        }
    }
}
