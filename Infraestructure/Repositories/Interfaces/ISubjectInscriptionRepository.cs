using Domain.Entities;

namespace Infraestructure.Repositories.Interfaces
{
    public interface ISubjectInscriptionRepository
    {
        public Task<SubjectInscription?> GetById(int id);
        public Task<SubjectInscription[]> GetByStudentUserId(int id);
        public Task<SubjectInscription[]> GetBySubjectId(int id);
        public Task<SubjectInscription[]> InscriptionOfMultplesSubjects(SubjectInscription[] subjectsInscriptions);
        public Task DeleteInscriptionsOfMultplesSubjects(int[] subjectsInscriptionsIds);
        public Task DeleteSubjectInscription(int subjectInscriptionId);
    }
}
