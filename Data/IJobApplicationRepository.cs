using CareerFlow.Models;

namespace CareerFlow.Data
{
    public interface IJobApplicationRepository
    {
        Task<List<JobApplication>> GetAllAsync();
        Task<JobApplication?> GetByIdAsync(int id);
        Task AddAsync(JobApplication jobApplication);
    }
}