using Domain.Entities;

namespace Infraestructure.Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        public Task<Subject[]> GetAll();
        public Task<Subject[]> GetByIds(int[] subjectsIds);
    }
}
