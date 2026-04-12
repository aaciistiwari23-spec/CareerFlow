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
                ExternalJobId = dto.JobId,
                JobTitle = dto.JobTitle,
                CompanyName = dto.CompanyName,
                Location = dto.Location,
                JobUrl = dto.JobUrl,
                Description = dto.DescriptionSnippet,
                SalaryInfo = dto.SalaryInfo,
                CategoryLabel = dto.CategoryLabel,
                CategoryTag = dto.CategoryTag,
                ContractType = dto.ContractType,
                ContractTime = dto.ContractTime,
                SourcePlatform = dto.SourcePlatform,
                CreatedUtc = dto.CreatedUtc,
                Notes = string.Empty,
                Stage = "Wishlist"
            };
        }
    }
}