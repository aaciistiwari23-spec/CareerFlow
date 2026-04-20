using CareerFlow.DTOs;
using CareerFlow.Models;
using CareerFlow.Utilities;

namespace CareerFlow;

public partial class JobDetailPage : ContentPage
{
    private JobSearchResultDto? _selectedJob;

    public JobDetailPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _selectedJob = App.SelectedJobResult;

        if (_selectedJob == null)
        {
            lblJobTitle.Text = "No job selected";
            lblCompanyName.Text = "";
            lblLocation.Text = "";
            lblSalaryInfo.Text = "";
            lblContractType.Text = "";
            lblContractTime.Text = "";
            lblCategory.Text = "";
            lblCreatedUtc.Text = "";
            lblDescription.Text = "No job summary available.";
            lblJobUrl.Text = "";
            return;
        }

        lblJobTitle.Text = string.IsNullOrWhiteSpace(_selectedJob.JobTitle)
            ? "No title"
            : _selectedJob.JobTitle;

        lblCompanyName.Text = string.IsNullOrWhiteSpace(_selectedJob.CompanyName)
            ? "Unknown company"
            : _selectedJob.CompanyName;

        lblLocation.Text = string.IsNullOrWhiteSpace(_selectedJob.Location)
            ? "Location: Not provided"
            : $"Location: {_selectedJob.Location}";

        lblSalaryInfo.Text = string.IsNullOrWhiteSpace(_selectedJob.SalaryInfo)
            ? "Salary: Not provided"
            : $"Salary: {_selectedJob.SalaryInfo}";

        lblContractType.Text = string.IsNullOrWhiteSpace(_selectedJob.ContractType)
            ? "Contract Type: Not provided"
            : $"Contract Type: {_selectedJob.ContractType}";

        lblContractTime.Text = string.IsNullOrWhiteSpace(_selectedJob.ContractTime)
            ? "Contract Time: Not provided"
            : $"Contract Time: {_selectedJob.ContractTime}";

        lblCategory.Text = string.IsNullOrWhiteSpace(_selectedJob.CategoryLabel)
            ? "Category: Not provided"
            : $"Category: {_selectedJob.CategoryLabel}";

        lblCreatedUtc.Text = string.IsNullOrWhiteSpace(_selectedJob.CreatedUtc)
            ? "Posted: Not provided"
            : $"Posted: {_selectedJob.CreatedUtc}";

        lblDescription.Text = string.IsNullOrWhiteSpace(_selectedJob.Description)
            ? "No job summary available."
            : _selectedJob.Description;

        lblJobUrl.Text = string.IsNullOrWhiteSpace(_selectedJob.JobUrl)
            ? "Not provided"
            : _selectedJob.JobUrl;
    }

    private async void BtnOpenJobUrl_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (_selectedJob == null || string.IsNullOrWhiteSpace(_selectedJob.JobUrl))
            {
                await DisplayAlert("Unavailable", "No job URL is available for this posting.", "OK");
                return;
            }

            await Launcher.Default.OpenAsync(_selectedJob.JobUrl);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Open Error", ex.Message, "OK");
        }
    }

    private async void BtnSaveToTracker_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (_selectedJob == null)
            {
                await DisplayAlert("Error", "No job is currently selected.", "OK");
                return;
            }

            JobApplication jobApplication = JobMapper.MapToJobApplication(_selectedJob);

            await App.JobApplicationRepo.AddAsync(jobApplication);

            await DisplayAlert("Success", "Job saved to tracker successfully.", "OK");
            await Shell.Current.GoToAsync("//SavedJobsPageTab");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Save Error", ex.Message, "OK");
        }
    }

    private async void BtnBackToSearch_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//JobSearchPage");
    }
}