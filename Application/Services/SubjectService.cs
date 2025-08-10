using Application.DTOs.Response;
using Application.Services.Interfaces;
using Domain.Entities;
using Infraestructure.Repositories;
using Infraestructure.Repositories.Interfaces;

namespace Application.Services
{
    public class SubjectService: ISubjectService
    {
        public readonly ISubjectRepository SubjectRepository;
        public SubjectService(ISubjectRepository subjectRepository)
        {
            SubjectRepository = subjectRepository;
        }

        public async Task<SubjectResponseDto[]> GetAll()
        {
            return (await SubjectRepository.GetAll()).Select(subject => new SubjectResponseDto(subject.Id, subject.Name, subject.Credits, subject.RegisterDate, subject.Teacher?.Id, $"{subject.Teacher?.FirstName} {subject.Teacher?.LastName}")).ToArray();
        }
    }
}
