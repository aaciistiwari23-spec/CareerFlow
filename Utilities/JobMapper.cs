using CareerFlow.DTOs;
using CareerFlow.Models;

namespace CareerFlow.Utilities
{
    public static class JobMapper
    {
        public static JobApplication MapToJobApplication(JobSearchResultDto dto)
        {
            return new JobApplication
            {
                JobTitle = dto.JobTitle,
                CompanyName = dto.CompanyName,
                Location = dto.Location,
                JobUrl = dto.JobUrl,
                SalaryInfo = dto.SalaryInfo,
                Notes = $"Saved from {dto.SourcePlatform}. {dto.DescriptionSnippet}",
                Stage = "Wishlist"
            };
        }
    }
}