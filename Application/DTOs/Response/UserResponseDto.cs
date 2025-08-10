namespace Application.DTOs.Response
{
    public class UserResponseDto
    {
        public int Id { get; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool ChangePasswordRequired { get; set; }
        public DateTime RegisterDate { get; set; }
        public RoleResponseDto? Role { get; set; }
        public UserResponseDto(
            int id,
            string firstName,
            string lastName,
            string email,
            bool changePasswordRequired,
            DateTime registerDate,
            int? roleId,
            string? roleName,
            DateTime? roleRegisterDate
        )
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            ChangePasswordRequired = changePasswordRequired;
            RegisterDate = registerDate;
            Role = (roleId != null && !string.IsNullOrEmpty(roleName) && roleRegisterDate != null) ? new RoleResponseDto(roleId.Value, roleName, roleRegisterDate.Value) : null;
        }
    }
}
