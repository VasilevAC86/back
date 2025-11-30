namespace back.Domain
{
    public class Todo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // название дела
        public string? Description { get; set; } // ? т.к. может быть пустым
        public bool IsCompleted { get; set; } // выполнено ли дело
        public int UserId { get; set; }
        public User User { get; set; } = null!;

    }
}
