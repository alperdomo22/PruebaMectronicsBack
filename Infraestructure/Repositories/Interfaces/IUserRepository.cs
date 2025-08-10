using Domain.Entities;

namespace Infraestructure.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task<User[]> GetAll();
        public Task<User?> GetById(int id);
        public Task<User?> GetByEmail(string email);
        public Task<User> Add(User user);
        public Task<User> Update(int id, User user);
        public Task Delete(int id);
        public Task<User> UpdateNewPassword(int id, string hashedPassword);
    }
}
