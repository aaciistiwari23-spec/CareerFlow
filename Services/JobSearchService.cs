using CareerFlow.DTOs;
using CareerFlow.Utilities;
using System.Text;
using System.Text.Json;

namespace CareerFlow.Services
{
    public class JobSearchService : IJobSearchService
    {
        private readonly HttpClient _httpClient;

        public JobSearchService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<JobSearchResultDto>> SearchJobsAsync(string keyword, string location)
        {
            if (string.IsNullOrWhiteSpace(ApiSettings.AppId) || string.IsNullOrWhiteSpace(ApiSettings.AppKey))
            {
                return new List<JobSearchResultDto>
                {
                    new JobSearchResultDto
                    {
                        JobTitle = "API key not configured yet",
                        CompanyName = "CareerFlow",
                        Location = location,
                        JobUrl = "",
                        DescriptionSnippet = "Add your Adzuna app_id and app_key in ApiSettings.cs",
                        SalaryInfo = "N/A",
                        SourcePlatform = "Setup"
                    }
                };
            }

            string encodedKeyword = Uri.EscapeDataString(keyword);
            string encodedLocation = Uri.EscapeDataString(location);

            string url =
                $"{ApiSettings.BaseUrl}/{ApiSettings.Country}/search/1" +
                $"?app_id={ApiSettings.AppId}" +
                $"&app_key={ApiSettings.AppKey}" +
                $"&results_per_page=10" +
                $"&what={encodedKeyword}" +
                $"&where={encodedLocation}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                byte[] errorBytes = await response.Content.ReadAsByteArrayAsync();
                string errorBody = Encoding.UTF8.GetString(errorBytes);
                throw new ApiException($"Job API request failed with status code {(int)response.StatusCode}. Response: {errorBody}");
            }

            byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();
            string json = Encoding.UTF8.GetString(responseBytes);

            AdzunaSearchResponseDto? rawResponse = JsonSerializer.Deserialize<AdzunaSearchResponseDto>(json);

            if (rawResponse == null || rawResponse.Results == null)
            {
                return new List<JobSearchResultDto>();
            }

            return rawResponse.Results.Select(job => new JobSearchResultDto
            {
                JobTitle = job.Title ?? "No title",
                CompanyName = job.Company?.DisplayName ?? "Unknown company",
                Location = job.Location?.DisplayName ?? "Unknown location",
                JobUrl = job.RedirectUrl ?? "",
                DescriptionSnippet = job.Description ?? "",
                SalaryInfo = BuildSalaryText(job.SalaryMin, job.SalaryMax),
                SourcePlatform = "Adzuna"
            }).ToList();
        }

        private string BuildSalaryText(decimal? min, decimal? max)
        {
            if (min == null && max == null)
                return "Not provided";

            if (min != null && max != null)
                return $"{min:0.##} - {max:0.##}";

            if (min != null)
                return $"From {min:0.##}";

            return $"Up to {max:0.##}";
        }
    }
}