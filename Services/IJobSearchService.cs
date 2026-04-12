using CareerFlow.DTOs;

namespace CareerFlow.Services
{
    public interface IJobSearchService
    {
        Task<List<JobSearchResultDto>> SearchJobsAsync(
            string keyword,
            string location,
            string excludeKeyword,
            string sortBy,
            decimal? minSalary,
            bool fullTimeOnly,
            bool permanentOnly);
    }
}