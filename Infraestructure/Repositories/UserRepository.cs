using Domain.Entities;
using Infraestructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infraestructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        public readonly ApplicationDBContext applicationDBContext;
        public readonly ILogActionsRepository LogActionsRepository;
        public UserRepository(ApplicationDBContext applicationDBContext, ILogActionsRepository logActionsRepository)
        {
            this.applicationDBContext = applicationDBContext;
            LogActionsRepository = logActionsRepository;
        }

        public async Task<User[]> GetAll()
        {
            return await applicationDBContext.User
                .Include(User => User.Role)
                .AsNoTracking()
                .ToArrayAsync();
        }

        public async Task<User?> GetById(int id)
        {
            return await applicationDBContext.User
                .Include(user => user.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Id == id);
        }

        public async Task<User?> GetByEmail(string email)
        {
            return await applicationDBContext.User
                .Include(user => user.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Email == email);
        }

        public async Task<User> Add(User user)
        {
            await applicationDBContext.User.AddAsync(user);
            await applicationDBContext.SaveChangesAsync();

            await LogActionsRepository.Add(new LogActions("User", "Add", "Se agrega nuevo usuario"));

            return user;
        }

        public async Task<User> Update(int id, User user)
        {
            User updateUser = await applicationDBContext.User.FirstAsync(user => user.Id == id);

            updateUser.FirstName = user.FirstName;
            updateUser.LastName = user.LastName;
            updateUser.Email = user.Email;
            updateUser.RoleId = user.RoleId;

            await applicationDBContext.SaveChangesAsync();

            await LogActionsRepository.Add(new LogActions("User", "Update", $"Se actualiza el usuario {id}"));

            return updateUser;
        }

        public async Task Delete(int id)
        {
            User deleteUser = await applicationDBContext.User.FirstAsync(user => user.Id == id);

            await LogActionsRepository.Add(new LogActions("User", "Delete", $"Se elimina el usuario {id}: {JsonSerializer.Serialize(deleteUser)}"));

            applicationDBContext.User.Remove(deleteUser);

            await applicationDBContext.SaveChangesAsync();

        }

        public async Task<User> UpdateNewPassword(int id, string hashedPassword)
        {
            User updateUser = await applicationDBContext.User.FirstAsync(user => user.Id == id);

            updateUser.Password = hashedPassword;
            updateUser.ChangePasswordRequired = false;

            await applicationDBContext.SaveChangesAsync();

            await LogActionsRepository.Add(new LogActions("User", "UpdatePassword", $"Se actualiza la contraseña para el usuario {id}"));

            return updateUser;
        }
    }
}
