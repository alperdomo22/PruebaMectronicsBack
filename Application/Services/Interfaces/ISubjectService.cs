using Application.DTOs.Response;

namespace Application.Services.Interfaces
{
    public interface ISubjectService
    {
        public Task<SubjectResponseDto[]> GetAll();
    }
}
