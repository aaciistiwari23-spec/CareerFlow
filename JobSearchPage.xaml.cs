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
}