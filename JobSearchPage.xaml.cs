using CareerFlow.DTOs;
using CareerFlow.Services;

namespace CareerFlow;

public partial class JobSearchPage : ContentPage
{
    private readonly IJobSearchService _jobSearchService;

    public JobSearchPage(IJobSearchService jobSearchService)
    {
        InitializeComponent();
        _jobSearchService = jobSearchService;
    }

    private async void BtnTestApi_Clicked(object sender, EventArgs e)
    {
        try
        {
            string keyword = txtKeyword.Text?.Trim() ?? "";
            string location = txtLocation.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await DisplayAlert("Validation", "Please enter a keyword.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(location))
            {
                await DisplayAlert("Validation", "Please enter a location.", "OK");
                return;
            }

            cvJobResults.ItemsSource = await _jobSearchService.SearchJobsAsync(keyword, location);
        }
        catch (Exception ex)
        {
            await DisplayAlert("API Error", ex.Message, "OK");
        }
    }

    private async void CvJobResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        try
        {
            if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
                return;

            JobSearchResultDto? selectedJob = e.CurrentSelection[0] as JobSearchResultDto;

            if (selectedJob == null)
                return;

            string route =
                $"{nameof(JobDetailPage)}" +
                $"?JobTitle={Uri.EscapeDataString(selectedJob.JobTitle)}" +
                $"&CompanyName={Uri.EscapeDataString(selectedJob.CompanyName)}" +
                $"&Location={Uri.EscapeDataString(selectedJob.Location)}" +
                $"&JobUrl={Uri.EscapeDataString(selectedJob.JobUrl)}" +
                $"&DescriptionSnippet={Uri.EscapeDataString(selectedJob.DescriptionSnippet)}" +
                $"&SalaryInfo={Uri.EscapeDataString(selectedJob.SalaryInfo)}" +
                $"&SourcePlatform={Uri.EscapeDataString(selectedJob.SourcePlatform)}";

            ((CollectionView)sender).SelectedItem = null;

            await Shell.Current.GoToAsync(route);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Navigation Error", ex.Message, "OK");
        }
    }
}