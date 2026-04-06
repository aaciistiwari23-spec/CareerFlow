using System.Text.Json.Serialization;

namespace CareerFlow.DTOs
{
    public class AdzunaSearchResponseDto
    {
        [JsonPropertyName("results")]
        public List<AdzunaJobDto> Results { get; set; } = new();
    }

    public class AdzunaJobDto
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("redirect_url")]
        public string? RedirectUrl { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("company")]
        public AdzunaCompanyDto? Company { get; set; }

        [JsonPropertyName("location")]
        public AdzunaLocationDto? Location { get; set; }

        [JsonPropertyName("salary_min")]
        public decimal? SalaryMin { get; set; }

        [JsonPropertyName("salary_max")]
        public decimal? SalaryMax { get; set; }
    }

    public class AdzunaCompanyDto
    {
        [JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }
    }

    public class AdzunaLocationDto
    {
        [JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }
    }
}