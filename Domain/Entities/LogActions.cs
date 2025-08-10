namespace Domain.Entities
{
    public class LogActions
    {
        public int Id { get; set; }
        public string Table { get; set; }
        public string Action { get; set; }
        public DateTime RegisterDate { get; set; }
        public string Description { get; set; }
        public LogActions(
            string table,
            string action,
            string description
        )
        {
            Table = table;
            Action = action;
            RegisterDate = DateTime.Now;
            Description = description;
        }
    }
}
