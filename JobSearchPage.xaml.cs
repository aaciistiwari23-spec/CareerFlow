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
        pkSortBy.SelectedIndex = 0;
    }

    private async void BtnSearchJobs_Clicked(object sender, EventArgs e)
    {
        try
        {
            string keyword = txtKeyword.Text?.Trim() ?? "";
            string location = txtLocation.Text?.Trim() ?? "";
            string excludeKeyword = txtExcludeKeyword.Text?.Trim() ?? "";
            string sortBy = pkSortBy.SelectedItem?.ToString() ?? "relevance";

            decimal? minSalary = null;
            if (decimal.TryParse(txtMinSalary.Text, out decimal salaryValue))
            {
                minSalary = salaryValue;
            }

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

            List<JobSearchResultDto> results = await _jobSearchService.SearchJobsAsync(
                keyword,
                location,
                excludeKeyword,
                sortBy,
                minSalary,
                chkFullTime.IsChecked,
                chkPermanent.IsChecked);

            cvJobResults.ItemsSource = results;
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

            ((CollectionView)sender).SelectedItem = null;

            App.SelectedJobResult = selectedJob;

            await Shell.Current.GoToAsync(nameof(JobDetailPage));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Navigation Error", ex.Message, "OK");
        }
    }
}