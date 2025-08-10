using Domain.Entities;

namespace Infraestructure.Seeds
{
    public static class SeedsUsers
    {
        public static User[] Users = new User[] {
            new User
                {
                    Id = 1,
                    FirstName = "José",
                    LastName = "Castro",
                    Email = "joseCastro@gmail.com",
                    Password = "AQAAAAIAAYagAAAAEFwW5jqLBqC/LEy9SL6abwWPAxYH4cWIoCmj4hOT9DavoD4xVocYuDXPdJp1q8qaoA==",//Admin123
                    ChangePasswordRequired = false,
                    RegisterDate = new DateTime(2025, 8, 7),
                    RoleId = 1
                },
                new User
                {
                    Id = 2,
                    FirstName = "Andrés",
                    LastName = "Perdomo",
                    Email = "andresPerdomo@gmail.com",
                    Password = "AQAAAAIAAYagAAAAEH6CI1ukag+2KnwX/turJtD13E/3WFDVLDYSYCqVGTvl6s3B1E114TzAJfy6I0cDJA==",//Estudiante123
                    ChangePasswordRequired = false,
                    RegisterDate = new DateTime(2025, 8, 7),
                    RoleId = 2
                },
                new User
                {
                    Id = 3,
                    FirstName = "Sofia",
                    LastName = "Gomez",
                    Email = "sofiaGomez@gmail.com",
                    Password = "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==",//Maestro123
                    ChangePasswordRequired = false,
                    RegisterDate = new DateTime(2025, 8, 7),
                    RoleId = 3
                },
                new User
                {
                    Id = 4,
                    FirstName = "Laura",
                    LastName = "Cardenas",
                    Email = "lauraCardenas@gmail.com",
                    Password = "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==",//Maestro123
                    ChangePasswordRequired = false,
                    RegisterDate = new DateTime(2025, 8, 7),
                    RoleId = 3
                },
                new User
                {
                    Id = 5,
                    FirstName = "German",
                    LastName = "Caldas",
                    Email = "germanCaldas@gmail.com",
                    Password = "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==",//Maestro123
                    ChangePasswordRequired = false,
                    RegisterDate = new DateTime(2025, 8, 7),
                    RoleId = 3
                },
                new User
                {
                    Id = 6,
                    FirstName = "Fernando",
                    LastName = "Diaz",
                    Email = "fernandoDiaz@gmail.com",
                    Password = "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==",//Maestro123
                    ChangePasswordRequired = false,
                    RegisterDate = new DateTime(2025, 8, 7),
                    RoleId = 3
                },
                new User
                {
                    Id = 7,
                    FirstName = "Valentina",
                    LastName = "Daza",
                    Email = "valentinaDaza@gmail.com",
                    Password = "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==",//Maestro123
                    ChangePasswordRequired = false,
                    RegisterDate = new DateTime(2025, 8, 7),
                    RoleId = 3
                }
        };
    }
}
