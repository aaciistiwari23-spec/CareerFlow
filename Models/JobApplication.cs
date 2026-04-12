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

        public string Description { get; set; } = string.Empty;
        public string SalaryInfo { get; set; } = string.Empty;

        public string CategoryLabel { get; set; } = string.Empty;
        public string CategoryTag { get; set; } = string.Empty;

        public string ContractType { get; set; } = string.Empty;
        public string ContractTime { get; set; } = string.Empty;

        public string SourcePlatform { get; set; } = string.Empty;
        public string ExternalJobId { get; set; } = string.Empty;
        public string CreatedUtc { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
        public string Stage { get; set; } = "Wishlist";

        public DateTime DateSaved { get; set; } = DateTime.Now;
        public DateTime? DateApplied { get; set; }

        public bool IsFavorite { get; set; }

        [Ignore]
        public string Summary => $"{JobTitle} - {CompanyName} ({Stage})";
    }
}