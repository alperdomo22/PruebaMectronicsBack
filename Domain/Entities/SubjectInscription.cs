namespace Domain.Entities
{
    public class SubjectInscription
    {
        public int Id { get; set; }
        public string Observation { get; set; }
        public int UserId { get; set; }
        public int SubjectId { get; set; }
        public User Student { get; set; }
        public Subject Subject { get; set; }
    }
}
