namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? Password { get; set; }
        public bool ChangePasswordRequired { get; set; }
        public DateTime RegisterDate { get; set; }
        public int? RoleId { get; set; }
        public Role? Role { get; set; }
        public ICollection<Subject> Subjects { get; set; }
        public ICollection<SubjectInscription> SubjectsInscriptions { get; set; }
        public User() { }
        public User(
            string firstName,
            string lastName,
            string email,
            bool changePasswordRequired,
            int? roleId
        )
        {
            List<string> requiredFields = new();

            if (string.IsNullOrEmpty(firstName))
                requiredFields.Add("Nombre");

            if (string.IsNullOrEmpty(lastName))
                requiredFields.Add("Apellido");

            if (string.IsNullOrEmpty(email))
                requiredFields.Add("Correo");

            if (requiredFields.Count > 0)
                throw new Exception($"Los siguientes campos son requeridos para el usuario: {string.Join(',', requiredFields)}");

            FirstName = firstName;
            LastName = lastName;
            Email = email;
            ChangePasswordRequired = changePasswordRequired;
            RegisterDate = DateTime.Now;
            RoleId = roleId;
        }
    }
}
