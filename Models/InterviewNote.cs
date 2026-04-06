using SQLite;

namespace CareerFlow.Models
{
    public class InterviewNote
    {
        [PrimaryKey, AutoIncrement]
        public int InterviewNoteId { get; set; }

        public int JobApplicationId { get; set; }
        public string NoteText { get; set; } = string.Empty;
        public DateTime? InterviewDate { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}