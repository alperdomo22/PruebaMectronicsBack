using Application.Services;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PruebaMectronicsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubjectController : ControllerBase
    {
        public readonly ISubjectService SubjectService;
        public SubjectController(ISubjectService subjectService)
        {
            SubjectService = subjectService;
        }

        /// <summary>
        /// Servicio encargado de consultar las asignaturas registradas en el sistema
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await SubjectService.GetAll());
        }
    }
}
