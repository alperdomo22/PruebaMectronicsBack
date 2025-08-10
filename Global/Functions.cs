using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Global
{
    public class Functions
    {
        private readonly IPasswordHasher<User> hasher = new PasswordHasher<User>();

        public string HashPassword(User user, string plainPassword)
        {
            return hasher.HashPassword(user, plainPassword);
        }

        public bool VerifyPassword(User user, string storedHash, string providedPassword)
        {
            var result = hasher.VerifyHashedPassword(user, storedHash, providedPassword);
            return result == PasswordVerificationResult.Success
                   || result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
