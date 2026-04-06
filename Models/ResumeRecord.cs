using SQLite;

namespace CareerFlow.Models
{
    public class ResumeRecord
    {
        [PrimaryKey, AutoIncrement]
        public int ResumeRecordId { get; set; }

        public string ResumeName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string VersionLabel { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; } = DateTime.Now;
    }
}