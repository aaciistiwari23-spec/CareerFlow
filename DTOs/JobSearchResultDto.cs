namespace CareerFlow.DTOs
{
    public class JobSearchResultDto
    {
        public string JobId { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobUrl { get; set; } = string.Empty;

        public string DescriptionSnippet { get; set; } = string.Empty;
        public string SalaryInfo { get; set; } = string.Empty;
        public string SourcePlatform { get; set; } = string.Empty;

        public string CategoryLabel { get; set; } = string.Empty;
        public string CategoryTag { get; set; } = string.Empty;
        public string ContractType { get; set; } = string.Empty;
        public string ContractTime { get; set; } = string.Empty;
        public string CreatedUtc { get; set; } = string.Empty;
    }
}