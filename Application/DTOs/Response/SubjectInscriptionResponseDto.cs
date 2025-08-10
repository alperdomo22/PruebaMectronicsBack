namespace Application.DTOs.Response
{
    public class SubjectInscriptionResponseDto
    {
        public int Id { get; set; }
        public string Observation { get; set; }
        public int UserId { get; set; }
        public int SubjectId { get; set; }
        public UserResponseDto Student { get; set; }
        public SubjectResponseDto Subject { get; set; }
        public SubjectInscriptionResponseDto(
            int id,
            string observation,
            int userId,
            int subjectId,
            UserResponseDto student,
            SubjectResponseDto subject
        )
        {
            Id = id;
            Observation = observation;
            UserId = userId;
            SubjectId = subjectId;
            Student = student;
            Subject = subject;
        }
    }
}
