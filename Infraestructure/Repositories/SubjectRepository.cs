using Domain.Entities;
using Infraestructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        public readonly ApplicationDBContext applicationDBContext;

        public SubjectRepository(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task<Subject[]> GetAll()
        {
            return await applicationDBContext.Subject
                .Include(User => User.Teacher)
                .AsNoTracking()
                .ToArrayAsync();
        }

        public async Task<Subject[]> GetByIds(int[] subjectsIds)
        {
            return await applicationDBContext.Subject
                .Include(subject => subject.Teacher)
                .AsNoTracking()
                .Where(subject => subjectsIds.Contains(subject.Id))
                .ToArrayAsync();
        }
    }
}
