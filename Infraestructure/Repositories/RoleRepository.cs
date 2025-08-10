using Domain.Entities;
using Infraestructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories
{
    public class RoleRepository: IRoleRepository
    {
        public readonly ApplicationDBContext applicationDBContext;
        public RoleRepository(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task<Role[]> GetAll()
        {
            return await applicationDBContext.Role
                .AsNoTracking()
                .ToArrayAsync();
        }

        public async Task<Role?> GetById(int id)
        {
            return await applicationDBContext.Role
                .AsNoTracking()
                .FirstOrDefaultAsync(role => role.Id == id);
        }

        public async Task<Role?> GetByName(string name)
        {
            return await applicationDBContext.Role
                .AsNoTracking()
                .FirstOrDefaultAsync(role => role.Name.ToLower() == name.ToLower());
        }

        public async Task<Role> Add(Role role)
        {
            await applicationDBContext.Role.AddAsync(role);
            await applicationDBContext.SaveChangesAsync();

            return role;
        }

        public async Task<Role> Update(int id, Role role)
        {
            Role updateRole = await applicationDBContext.Role.FirstAsync(role => role.Id == id);

            updateRole.Name = role.Name;

            await applicationDBContext.SaveChangesAsync();

            return updateRole;
        }

        public async Task Delete(int id)
        {
            Role deleteRole = await applicationDBContext.Role.FirstAsync(role => role.Id == id);

            applicationDBContext.Role.Remove(deleteRole);

            await applicationDBContext.SaveChangesAsync();
        }
    }
}
