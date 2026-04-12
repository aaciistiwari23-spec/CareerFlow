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
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        }

        public async Task<List<JobSearchResultDto>> SearchJobsAsync(
            string keyword,
            string location,
            string excludeKeyword,
            string sortBy,
            decimal? minSalary,
            bool fullTimeOnly,
            bool permanentOnly)
        {
            string encodedKeyword = Uri.EscapeDataString(keyword);
            string encodedLocation = Uri.EscapeDataString(location);

            StringBuilder urlBuilder = new();
            urlBuilder.Append($"{ApiSettings.BaseUrl}/{ApiSettings.Country}/search/1");
            urlBuilder.Append($"?app_id={ApiSettings.AppId}");
            urlBuilder.Append($"&app_key={ApiSettings.AppKey}");
            urlBuilder.Append("&results_per_page=20");
            urlBuilder.Append("&content-type=application/json");
            urlBuilder.Append($"&what={encodedKeyword}");
            urlBuilder.Append($"&where={encodedLocation}");

            if (!string.IsNullOrWhiteSpace(excludeKeyword))
            {
                urlBuilder.Append($"&what_exclude={Uri.EscapeDataString(excludeKeyword)}");
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                urlBuilder.Append($"&sort_by={Uri.EscapeDataString(sortBy)}");
            }

            if (minSalary.HasValue)
            {
                urlBuilder.Append($"&salary_min={minSalary.Value}");
            }

            if (fullTimeOnly)
            {
                urlBuilder.Append("&full_time=1");
            }

            if (permanentOnly)
            {
                urlBuilder.Append("&permanent=1");
            }

            HttpResponseMessage response = await _httpClient.GetAsync(urlBuilder.ToString());

            if (!response.IsSuccessStatusCode)
            {
                byte[] errorBytes = await response.Content.ReadAsByteArrayAsync();
                string errorBody = Encoding.UTF8.GetString(errorBytes);
                throw new ApiException($"Job API request failed with status code {(int)response.StatusCode}. Response: {errorBody}");
            }

            byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();
            string json = Encoding.UTF8.GetString(responseBytes);

            AdzunaSearchResponseDto? rawResponse =
                JsonSerializer.Deserialize<AdzunaSearchResponseDto>(json);

            if (rawResponse == null || rawResponse.Results == null)
            {
                return new List<JobSearchResultDto>();
            }

            return rawResponse.Results.Select(job => new JobSearchResultDto
            {
                JobId = job.Id ?? "",
                JobTitle = job.Title ?? "No title",
                CompanyName = job.Company?.DisplayName ?? "Unknown company",
                Location = job.Location?.DisplayName ?? "Unknown location",
                JobUrl = job.RedirectUrl ?? "",
                DescriptionSnippet = job.Description ?? "",
                SalaryInfo = BuildSalaryText(job.SalaryMin, job.SalaryMax),
                SourcePlatform = "Adzuna",
                CategoryLabel = job.Category?.Label ?? "",
                CategoryTag = job.Category?.Tag ?? "",
                ContractType = job.ContractType ?? "",
                ContractTime = job.ContractTime ?? "",
                CreatedUtc = job.Created ?? ""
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