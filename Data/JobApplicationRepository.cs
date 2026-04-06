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

            _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

            await _database.CreateTableAsync<JobApplication>();
            await _database.CreateTableAsync<Reminder>();
            await _database.CreateTableAsync<InterviewNote>();
            await _database.CreateTableAsync<ResumeRecord>();
            await _database.CreateTableAsync<PortalAccountDetail>();
        }

        public async Task<List<JobApplication>> GetAllAsync()
        {
            await Init();
            return await _database!.Table<JobApplication>()
                .OrderBy(j => j.CompanyName)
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
            await _database!.InsertAsync(jobApplication);
        }
    }
}