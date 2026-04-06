using SQLite;

namespace CareerFlow.Models
{
    public class JobApplication
    {
        [PrimaryKey, AutoIncrement]
        public int JobApplicationId { get; set; }

        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobUrl { get; set; } = string.Empty;
        public string SalaryInfo { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Stage { get; set; } = "Wishlist";
        public DateTime DateSaved { get; set; } = DateTime.Now;
        public DateTime? DateApplied { get; set; }
        public bool IsFavorite { get; set; }

        [Ignore]
        public string Summary => $"{JobTitle} - {CompanyName} ({Stage})";
    }
}