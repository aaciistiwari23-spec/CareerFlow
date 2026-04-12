using CareerFlow.DTOs;
using CareerFlow.Models;
using CareerFlow.Utilities;

namespace CareerFlow;

[QueryProperty(nameof(JobTitle), "JobTitle")]
[QueryProperty(nameof(CompanyName), "CompanyName")]
[QueryProperty(nameof(Location), "Location")]
[QueryProperty(nameof(JobUrl), "JobUrl")]
[QueryProperty(nameof(DescriptionSnippet), "DescriptionSnippet")]
[QueryProperty(nameof(SalaryInfo), "SalaryInfo")]
[QueryProperty(nameof(SourcePlatform), "SourcePlatform")]
public partial class JobDetailPage : ContentPage
{
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string JobUrl { get; set; } = string.Empty;
    public string DescriptionSnippet { get; set; } = string.Empty;
    public string SalaryInfo { get; set; } = string.Empty;
    public string SourcePlatform { get; set; } = string.Empty;

    public JobDetailPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void BtnSaveToTracker_Clicked(object sender, EventArgs e)
    {
        try
        {
            JobSearchResultDto dto = new()
            {
                JobTitle = JobTitle,
                CompanyName = CompanyName,
                Location = Location,
                JobUrl = JobUrl,
                DescriptionSnippet = DescriptionSnippet,
                SalaryInfo = SalaryInfo,
                SourcePlatform = SourcePlatform
            };

            JobApplication jobApplication = JobMapper.MapToJobApplication(dto);

            await App.JobApplicationRepo.AddAsync(jobApplication);

            await DisplayAlert("Success", "Job saved to tracker successfully.", "OK");
            await Shell.Current.GoToAsync(nameof(SavedJobsPage));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Save Error", ex.Message, "OK");
        }
    }
}