namespace CareerFlow.DTOs
{
    public class JobSearchResultDto
    {
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobUrl { get; set; } = string.Empty;
        public string DescriptionSnippet { get; set; } = string.Empty;
        public string SalaryInfo { get; set; } = string.Empty;
        public string SourcePlatform { get; set; } = string.Empty;
    }
}