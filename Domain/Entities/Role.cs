namespace Domain.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime RegisterDate { get; set; }
        public ICollection<User> Users { get; set; }
        public Role() { }
        public Role(string name)
        {
            Name = name;
            RegisterDate = DateTime.Now;
        }
    }
}
