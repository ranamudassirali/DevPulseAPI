namespace DevPulseAPI.Models
{
    public class DailyLog
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Mood { get; set; } = string.Empty;
        public int ProductivityScore { get; set; }
        public double HoursWorked { get; set; }
        public string TasksDone { get; set; } = string.Empty;
        public string Blockers { get; set; } = string.Empty;
    }
}