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
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("redirect_url")]
        public string? RedirectUrl { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("created")]
        public string? Created { get; set; }

        [JsonPropertyName("company")]
        public AdzunaCompanyDto? Company { get; set; }

        [JsonPropertyName("location")]
        public AdzunaLocationDto? Location { get; set; }

        [JsonPropertyName("salary_min")]
        public decimal? SalaryMin { get; set; }

        [JsonPropertyName("salary_max")]
        public decimal? SalaryMax { get; set; }

        [JsonPropertyName("contract_type")]
        public string? ContractType { get; set; }

        [JsonPropertyName("contract_time")]
        public string? ContractTime { get; set; }

        [JsonPropertyName("category")]
        public AdzunaCategoryDto? Category { get; set; }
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

    public class AdzunaCategoryDto
    {
        [JsonPropertyName("label")]
        public string? Label { get; set; }

        [JsonPropertyName("tag")]
        public string? Tag { get; set; }
    }
}