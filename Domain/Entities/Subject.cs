using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }
        public DateTime RegisterDate { get; set; }
        public int? UserId { get; set; }
        public User? Teacher { get; set; }
        public ICollection<SubjectInscription> SubjectsInscriptions { get; set; }
        public Subject() { }
    }
}
