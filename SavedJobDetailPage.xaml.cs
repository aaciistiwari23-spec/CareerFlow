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
            lblLocation.Text = string.IsNullOrWhiteSpace(job.Location) ? "Location: Not provided" : $"Location: {job.Location}";
            lblStage.Text = $"Stage: {job.Stage}";
            lblSalaryInfo.Text = string.IsNullOrWhiteSpace(job.SalaryInfo) ? "Salary: Not provided" : $"Salary: {job.SalaryInfo}";
            lblSourcePlatform.Text = string.IsNullOrWhiteSpace(job.SourcePlatform) ? "Source: Not provided" : $"Source: {job.SourcePlatform}";
            lblCategory.Text = string.IsNullOrWhiteSpace(job.CategoryLabel) ? "Category: Not provided" : $"Category: {job.CategoryLabel}";
            lblContractType.Text = string.IsNullOrWhiteSpace(job.ContractType) ? "Contract Type: Not provided" : $"Contract Type: {job.ContractType}";
            lblContractTime.Text = string.IsNullOrWhiteSpace(job.ContractTime) ? "Contract Time: Not provided" : $"Contract Time: {job.ContractTime}";
            lblCreatedUtc.Text = string.IsNullOrWhiteSpace(job.CreatedUtc) ? "Posted: Not provided" : $"Posted: {job.CreatedUtc}";
            lblJobUrl.Text = string.IsNullOrWhiteSpace(job.JobUrl) ? "Not provided" : job.JobUrl;
            lblDescription.Text = string.IsNullOrWhiteSpace(job.Description) ? "No description available" : job.Description;
            lblNotes.Text = string.IsNullOrWhiteSpace(job.Notes) ? "No notes" : job.Notes;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Load Error", ex.Message, "OK");
        }
    }
}