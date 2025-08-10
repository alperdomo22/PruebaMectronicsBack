using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Services.Interfaces;
using Domain.Entities;
using Global;
using Infraestructure.Repositories.Interfaces;
using System.Linq;

namespace Application.Services
{
    public class SubjectInscriptionService : ISubjectInscriptionService
    {
        public readonly ISubjectInscriptionRepository SubjectInscriptionRepository;
        public readonly IUserRepository UserRepository;
        public readonly ISubjectRepository SubjectRepository;

        public SubjectInscriptionService(ISubjectInscriptionRepository subjectInscriptionRepository, IUserRepository userRepository, ISubjectRepository subjectRepository)
        {
            SubjectInscriptionRepository = subjectInscriptionRepository;
            UserRepository = userRepository;
            SubjectRepository = subjectRepository;
        }

        public async Task<GeneralResponseDto<SubjectInscriptionResponseDto[]>> GetByStudentUserId(int id)
        {
            SubjectInscription[] subjectsInscription = await SubjectInscriptionRepository.GetByStudentUserId(id);

            return new GeneralResponseDto<SubjectInscriptionResponseDto[]>
            {
                Success = true,
                Description = "Consulta realizada con exito",
                Data = subjectsInscription
                    .Select(subjectInscription => EntityToDto(subjectInscription))
                    .ToArray()
            };
        }

        public async Task<GeneralResponseDto<SubjectInscriptionResponseDto[]>> GetBySubjectId(int id)
        {
            SubjectInscription[] subjectsInscriptions = await SubjectInscriptionRepository.GetBySubjectId(id);

            return new GeneralResponseDto<SubjectInscriptionResponseDto[]>
            {
                Success = true,
                Description = "Consulta realizada con exito",
                Data = subjectsInscriptions
                    .Select(subjectInscription => EntityToDto(subjectInscription))
                    .ToArray()
            };
        }

        public async Task<GeneralResponseDto<SubjectInscription[]>> InscriptionOfMultplesSubjects(SubjectInscriptionRequestDto subjectsInscriptions)
        {
            SubjectInscription[] newSubjectsInscriptions = await ValidateInscriptionOfMultplesSubjects(subjectsInscriptions);

            await SubjectInscriptionRepository.InscriptionOfMultplesSubjects(newSubjectsInscriptions);

            return new GeneralResponseDto<SubjectInscription[]>
            {
                Success = true,
                Description = "Inscripción de materias realizada con exito",
                Data = newSubjectsInscriptions
            };
        }

        public async Task<GeneralResponseDto<bool>> DeleteInscriptionsOfMultplesSubjects(int[] subjectsInscriptionsIds)
        {
            await SubjectInscriptionRepository.DeleteInscriptionsOfMultplesSubjects(subjectsInscriptionsIds);

            return new GeneralResponseDto<bool>
            {
                Success = true,
                Description = "Se eliminaron correctamente las inscripciones de materias",
                Data = true
            };
        }

        public async Task<GeneralResponseDto<bool>> DeleteSubjectInscription(int subjectInscriptionId)
        {
            await ValidateDeleteSubjectInscription(subjectInscriptionId);

            await SubjectInscriptionRepository.DeleteSubjectInscription(subjectInscriptionId);

            return new GeneralResponseDto<bool>
            {
                Success = true,
                Description = "Se eliminó con exito la inscripción de la materia",
                Data = true
            };
        }

        private async Task<SubjectInscription[]> ValidateInscriptionOfMultplesSubjects(SubjectInscriptionRequestDto subjectsInscriptions)
        {
            User? userStudent = await UserRepository.GetById(subjectsInscriptions.UserStudentId);

            if (userStudent == null)
                throw new Exception($"El usuario con id {subjectsInscriptions.UserStudentId} no existe");

            if (userStudent.RoleId != Constantes.StudentRoleId)
                throw new Exception($"El usuario con id {subjectsInscriptions.UserStudentId} no es un estudiante");

            if (subjectsInscriptions.Subjects.Count() > 3)
                throw new Exception("Se pueden inscribir máximo 3 materias por estudiante");

            Subject[] subjectsToInscribe = await SubjectRepository.GetByIds(subjectsInscriptions.Subjects.Select(subject => subject.Id).ToArray());

            var teacherUserIds = subjectsToInscribe
                .GroupBy(subject => subject.Teacher?.Id)
                .Select(group => new
                {
                    UserId = group.Key,
                    Amount = group.Count()
                })
                .ToArray();

            if (teacherUserIds.Any(teacher => teacher.Amount > 1))
                throw new Exception("Un estudiante no puede inscribir más de una materia con el mismo maestro");

            SubjectInscription[] subjectInscriptionByStudent = await SubjectInscriptionRepository.GetByStudentUserId(subjectsInscriptions.UserStudentId);

            if ((subjectInscriptionByStudent.Length + subjectsInscriptions.Subjects.Count()) > 3)
                throw new Exception($"Ya tiene inscritas {subjectInscriptionByStudent.Length} materias, puede inscribir unicamente {3 - subjectInscriptionByStudent.Length} materias más");

            int[] idsToSubjectsInscriptionByStudent = subjectInscriptionByStudent.Select(subjectInscription => subjectInscription.Subject.Id).ToArray();

            int[] repeatedSubjects = subjectsInscriptions.Subjects.Where(subject => idsToSubjectsInscriptionByStudent.Contains(subject.Id)).Select(subject => subject.Id).ToArray();

            if (repeatedSubjects.Length > 0)
            {
                string[] repeatedSubjectsNames = subjectsToInscribe.Where(subject => repeatedSubjects.Contains(subject.Id)).Select(subject => subject.Name).ToArray();
                throw new Exception($"Las siguientes materias ya se encuentran inscritas: {string.Join(',', repeatedSubjectsNames)}");
            }

            return subjectsInscriptions.Subjects
                .Select(subject => new SubjectInscription
                {
                    UserId = subjectsInscriptions.UserStudentId,
                    SubjectId = subject.Id,
                    Observation = subject.Observation
                })
                .ToArray();
        }

        private SubjectInscriptionResponseDto EntityToDto(SubjectInscription subjectInscription)
        {
            return new SubjectInscriptionResponseDto(
                        subjectInscription.Id,
                        subjectInscription.Observation,
                        subjectInscription.UserId,
                        subjectInscription.SubjectId,
                        new UserResponseDto(
                            subjectInscription.Student.Id,
                            subjectInscription.Student.FirstName,
                            subjectInscription.Student.LastName,
                            subjectInscription.Student.Email,
                            subjectInscription.Student.ChangePasswordRequired,
                            subjectInscription.Student.RegisterDate,
                            subjectInscription.Student.RoleId,
                            subjectInscription.Student.Role?.Name,
                            subjectInscription.Student.Role?.RegisterDate
                        ),
                        new SubjectResponseDto(
                            subjectInscription.Subject.Id,
                            subjectInscription.Subject.Name,
                            subjectInscription.Subject.Credits,
                            subjectInscription.Subject.RegisterDate,
                            subjectInscription.Subject.UserId,
                            subjectInscription.Subject.Teacher?.FirstName
                        )
                    );
        }

        private async Task ValidateDeleteSubjectInscription(int subjectInscriptionId)
        {
            if ((await SubjectInscriptionRepository.GetById(subjectInscriptionId)) == null)
                throw new Exception($"No se encontró una materia inscrita con el Id {subjectInscriptionId}");
        }
    }
}
