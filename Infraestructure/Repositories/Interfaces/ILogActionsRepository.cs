using Domain.Entities;

namespace Infraestructure.Repositories.Interfaces
{
    public interface ILogActionsRepository
    {
        public Task<LogActions> Add(LogActions logAction);
    }
}
