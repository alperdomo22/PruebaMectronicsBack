using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request
{
    public class SubjectInscriptionRequestDto
    {
        [Required]
        public int UserStudentId { get; set; }
        [Required]
        public SubjectRequestDto[] Subjects { get; set; }
    }

    public class SubjectRequestDto
    {
        public int Id { get; set; }
        public string Observation { get; set; }
    }
}
