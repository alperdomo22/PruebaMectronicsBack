using Application.DTOs.Request;
using Application.Services;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PruebaMectronicsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubjectInscriptionController: ControllerBase
    {
        public readonly ISubjectInscriptionService SubjectInscriptionService;

        public SubjectInscriptionController(ISubjectInscriptionService subjectInscriptionService)
        {
            SubjectInscriptionService = subjectInscriptionService;
        }

        /// <summary>
        /// Servicio encargado de consultar la inscripción de materias por id de la materia
        /// </summary>
        /// <param name="id">Id de la asignatura</param>
        /// <returns></returns>
        [HttpGet("GetBySubjectId/{id}")]
        public async Task<IActionResult> GetBySubjectId(int id)
        {
            return Ok(await SubjectInscriptionService.GetBySubjectId(id));
        }

        /// <summary>
        /// Servicio encargado de consultar las materias inscritas por estudiante
        /// </summary>
        /// <param name="id">Id del usuario estudiante</param>
        /// <returns></returns>
        [HttpGet("GetByUSerStudentId/{id}")]
        public async Task<IActionResult> GetByStudentUserId(int id)
        {
            return Ok(await SubjectInscriptionService.GetByStudentUserId(id));
        }

        /// <summary>
        /// Servicio encargado de realizar la inscripción de materias por estudiante
        /// </summary>
        /// <param name="subjectsInscriptions">Objeto con propiedades para inscribir materias por estudiante</param>
        /// <returns></returns>
        [HttpPost("InscriptionOfMultplesSubjects")]
        public async Task<IActionResult> InscriptionOfMultplesSubjects([FromBody] SubjectInscriptionRequestDto subjectsInscriptions)
        {
            return Ok(await SubjectInscriptionService.InscriptionOfMultplesSubjects(subjectsInscriptions));
        }

        /// <summary>
        /// Servicio encargado de eliminar la inscripción de una materia para un estudiante
        /// </summary>
        /// <param name="id">Id de la inscripción de la materia</param>
        /// <returns></returns>
        [HttpDelete("DeleteSubjectInscription/{id}")]
        public async Task<IActionResult> DeleteSubjectInscription(int id)
        {
            return Ok(await SubjectInscriptionService.DeleteSubjectInscription(id));
        }
    }
}
