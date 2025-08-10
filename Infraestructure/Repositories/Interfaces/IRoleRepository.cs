using Domain.Entities;

namespace Infraestructure.Repositories.Interfaces
{
    public interface IRoleRepository
    {
        public Task<Role[]> GetAll();
        public Task<Role?> GetById(int id);
        public Task<Role?> GetByName(string name);
        public Task<Role> Add(Role role);
        public Task<Role> Update(int id, Role role);
        public Task Delete(int id);
    }
}
