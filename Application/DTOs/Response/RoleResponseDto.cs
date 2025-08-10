namespace Application.DTOs.Response
{
    public class RoleResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime RegisterDate { get; set; }
        public RoleResponseDto(
            int id,
            string name,
            DateTime registerDate
        )
        {
            Id = id;
            Name = name;
            RegisterDate = registerDate;
        }
    }
}
