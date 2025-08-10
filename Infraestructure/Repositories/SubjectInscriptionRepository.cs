using Domain.Entities;
using Infraestructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infraestructure.Repositories
{
    public class SubjectInscriptionRepository : ISubjectInscriptionRepository
    {
        public readonly ApplicationDBContext applicationDBContext;
        public readonly ILogActionsRepository LogActionsRepository;

        public SubjectInscriptionRepository(ApplicationDBContext applicationDBContext, ILogActionsRepository logActionsRepository)
        {
            this.applicationDBContext = applicationDBContext;
            LogActionsRepository = logActionsRepository;
        }

        public async Task<SubjectInscription?> GetById(int id)
        {
            return await applicationDBContext.SubjectInscription
                .AsNoTracking()
                .FirstOrDefaultAsync(subjectInscription => subjectInscription.Id == id);
        }

        public async Task<SubjectInscription[]> GetByStudentUserId(int id)
        {
            return await applicationDBContext.SubjectInscription
                .Include(subjectInscription => subjectInscription.Student)
                .Include(subjectInscription => subjectInscription.Subject)
                .AsNoTracking()
                .Where(subjectInscription => subjectInscription.UserId == id)
                .ToArrayAsync();
        }

        public async Task<SubjectInscription[]> GetBySubjectId(int id)
        {
            return await applicationDBContext.SubjectInscription
                .Include(subjectInscription => subjectInscription.Student)
                .Include(subjectInscription => subjectInscription.Subject)
                .AsNoTracking()
                .Where(subjectInscription => subjectInscription.SubjectId == id)
                .ToArrayAsync();
        }

        public async Task<SubjectInscription[]> InscriptionOfMultplesSubjects(SubjectInscription[] subjectsInscriptions)
        {
            await LogActionsRepository.Add(new LogActions("SubjectInscription", "Add", $"Se agregan las siguientes inscripciones de materias: {JsonSerializer.Serialize(subjectsInscriptions)}"));

            await applicationDBContext.SubjectInscription
                .AddRangeAsync(subjectsInscriptions);

            await applicationDBContext.SaveChangesAsync();

            return subjectsInscriptions;
        }

        public async Task DeleteInscriptionsOfMultplesSubjects(int[] subjectsInscriptionsIds)
        {
            SubjectInscription[] subjectsInscriptions = await applicationDBContext.SubjectInscription.Where(subjectInscription => subjectsInscriptionsIds.Contains(subjectInscription.Id)).ToArrayAsync();

            applicationDBContext.SubjectInscription.RemoveRange(subjectsInscriptions);

            await applicationDBContext.SaveChangesAsync();
        }

        public async Task DeleteSubjectInscription(int subjectInscriptionId)
        {
            SubjectInscription subjectsInscriptions = await applicationDBContext.SubjectInscription.FirstAsync(subjectInscription => subjectInscription.Id == subjectInscriptionId);

            await LogActionsRepository.Add(new LogActions("SubjectInscription", "Delete", $"Se elimina la inscripción de la materia con id {subjectInscriptionId}: {JsonSerializer.Serialize(subjectsInscriptions)}"));

            applicationDBContext.SubjectInscription.Remove(subjectsInscriptions);

            await applicationDBContext.SaveChangesAsync();
        }
    }
}
