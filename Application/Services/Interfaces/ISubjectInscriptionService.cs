using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Services.Interfaces
{
    public interface ISubjectInscriptionService
    {
        public Task<GeneralResponseDto<SubjectInscriptionResponseDto[]>> GetBySubjectId(int id);
        public Task<GeneralResponseDto<SubjectInscriptionResponseDto[]>> GetByStudentUserId(int id);
        public Task<GeneralResponseDto<SubjectInscription[]>> InscriptionOfMultplesSubjects(SubjectInscriptionRequestDto subjectsInscriptions);
        public Task<GeneralResponseDto<bool>> DeleteInscriptionsOfMultplesSubjects(int[] subjectsInscriptionsIds);
        public Task<GeneralResponseDto<bool>> DeleteSubjectInscription(int subjectInscriptionId);
    }
}
