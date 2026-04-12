using CareerFlow.Models;

namespace CareerFlow;

[QueryProperty(nameof(JobApplicationId), "JobApplicationId")]
public partial class SavedJobDetailPage : ContentPage
{
    private int _jobApplicationId;

    public string JobApplicationId
    {
        set
        {
            if (int.TryParse(value, out int id))
            {
                _jobApplicationId = id;
            }
        }
    }

    public SavedJobDetailPage()
    {
        InitializeComponent();
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await LoadJobAsync();
    }

    private async Task LoadJobAsync()
    {
        try
        {
            JobApplication? job = await App.JobApplicationRepo.GetByIdAsync(_jobApplicationId);

            if (job == null)
            {
                await DisplayAlert("Not Found", "The selected job could not be found.", "OK");
                return;
            }

            lblJobTitle.Text = job.JobTitle;
            lblCompanyName.Text = job.CompanyName;
            lblLocation.Text = job.Location;
            lblStage.Text = job.Stage;
            lblSalaryInfo.Text = string.IsNullOrWhiteSpace(job.SalaryInfo) ? "Not provided" : job.SalaryInfo;
            lblJobUrl.Text = string.IsNullOrWhiteSpace(job.JobUrl) ? "Not provided" : job.JobUrl;
            lblNotes.Text = string.IsNullOrWhiteSpace(job.Notes) ? "No notes" : job.Notes;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Load Error", ex.Message, "OK");
        }
    }
}