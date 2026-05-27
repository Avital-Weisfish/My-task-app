namespace Services.DTOs
{
    public class TaskDto
    {
        public int TaskID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; }
    }
}
