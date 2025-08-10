using Domain.Entities;

namespace Infraestructure.Seeds
{
    public static class SeedsRoles
    {
        public static Role[] Roles = new Role[] {
            new Role { Id = 1, Name = "Administrador", RegisterDate = new DateTime(2025, 8, 7) },
            new Role { Id = 2, Name = "Estudiante", RegisterDate = new DateTime(2025, 8, 7) },
            new Role { Id = 3, Name = "Maestro", RegisterDate = new DateTime(2025, 8, 7) }
        };
    }
}
