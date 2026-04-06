using SQLite;

namespace CareerFlow.Models
{
    public class Reminder
    {
        [PrimaryKey, AutoIncrement]
        public int ReminderId { get; set; }

        public int JobApplicationId { get; set; }
        public string ReminderText { get; set; } = string.Empty;
        public DateTime ReminderDate { get; set; } = DateTime.Now;
        public bool IsCompleted { get; set; }

        [Ignore]
        public string Summary => $"{ReminderText} - {ReminderDate:d}";
    }
}