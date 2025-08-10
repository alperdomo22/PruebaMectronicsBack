namespace Application.DTOs.Response
{
    public class SubjectResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }
        public DateTime RegisterDate { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public SubjectResponseDto(
            int id,
            string name,
            int credits,
            DateTime registerDate,
            int? userId,
            string? userName
        )
        {
            Id = id;
            Name = name;
            Credits = credits;
            RegisterDate = registerDate;
            UserId = userId;
            UserName = userName;
        }
    }
}
