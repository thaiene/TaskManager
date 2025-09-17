namespace TaskManager.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Pendente"; // Pendente, Em Andamento, Concluída
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}