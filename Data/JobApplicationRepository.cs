using CareerFlow.Models;
using SQLite;

namespace CareerFlow.Data
{
    public class JobApplicationRepository : IJobApplicationRepository
    {
        private SQLiteAsyncConnection? _database;

        private async Task Init()
        {
            if (_database != null)
                return;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "careerflow.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<JobApplication>();
        }

        public async Task<List<JobApplication>> GetAllAsync()
        {
            await Init();
            return await _database!.Table<JobApplication>()
                                   .OrderByDescending(j => j.DateSaved)
                                   .ToListAsync();
        }

        public async Task<JobApplication?> GetByIdAsync(int id)
        {
            await Init();
            return await _database!.Table<JobApplication>()
                                   .FirstOrDefaultAsync(j => j.JobApplicationId == id);
        }

        public async Task AddAsync(JobApplication jobApplication)
        {
            await Init();
            jobApplication.DateSaved = DateTime.Now;
            jobApplication.LastUpdated = DateTime.Now;
            await _database!.InsertAsync(jobApplication);
        }

        public async Task UpdateAsync(JobApplication jobApplication)
        {
            await Init();
            jobApplication.LastUpdated = DateTime.Now;
            await _database!.UpdateAsync(jobApplication);
        }

        public async Task DeleteAsync(int id)
        {
            await Init();

            JobApplication? job = await GetByIdAsync(id);
            if (job != null)
            {
                await _database!.DeleteAsync(job);
            }
        }

        public async Task<List<JobApplication>> GetJobsWithRemindersAsync()
        {
            await Init();

            return await _database!.Table<JobApplication>()
                                   .Where(j => j.ReminderDate != null)
                                   .OrderBy(j => j.ReminderDate)
                                   .ToListAsync();
        }
    }
}