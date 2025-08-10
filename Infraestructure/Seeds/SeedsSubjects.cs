using Domain.Entities;

namespace Infraestructure.Seeds
{
    public static class SeedsSubjects
    {
        public static Subject[] Subjects = new Subject[] {
            new Subject { Id = 1, Name = "Matemáticas", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 3 },
            new Subject { Id = 2, Name = "Ciencias", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 3 },
            new Subject { Id = 3, Name = "Sociales", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 4 },
            new Subject { Id = 4, Name = "Física", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 4 },
            new Subject { Id = 5, Name = "Química", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 5 },
            new Subject { Id = 6, Name = "Electricidad", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 5 },
            new Subject { Id = 7, Name = "Programación", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 6 },
            new Subject { Id = 8, Name = "Inglés", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 6 },
            new Subject { Id = 9, Name = "Español", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 7 },
            new Subject { Id = 10, Name = "Economía", Credits = 3, RegisterDate = new DateTime(2025, 8, 7), UserId = 7 }
        };
    }
}
