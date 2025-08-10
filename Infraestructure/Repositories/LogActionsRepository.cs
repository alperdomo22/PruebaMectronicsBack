using Domain.Entities;
using Infraestructure.Repositories.Interfaces;

namespace Infraestructure.Repositories
{
    public class LogActionsRepository: ILogActionsRepository
    {
        public readonly ApplicationDBContext applicationDBContext;
        public LogActionsRepository(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task<LogActions> Add(LogActions logAction)
        {
            await applicationDBContext.LogActions.AddAsync(logAction);
            await applicationDBContext.SaveChangesAsync();

            return logAction;
        }
    }
}
