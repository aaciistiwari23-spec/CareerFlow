using CareerFlow.Models;

namespace CareerFlow;

public partial class SavedJobsPage : ContentPage
{
    public SavedJobsPage()
    {
        InitializeComponent();
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await LoadJobsAsync();
    }

    private async Task LoadJobsAsync()
    {
        try
        {
            List<JobApplication> jobs = await App.JobApplicationRepo.GetAllAsync();

            cvSavedJobs.ItemsSource = jobs;
            emptyStateCard.IsVisible = jobs.Count == 0;
            cvSavedJobs.IsVisible = jobs.Count > 0;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error Loading Jobs", ex.Message, "OK");
        }
    }

    private async void BtnAddSampleJob_Clicked(object sender, EventArgs e)
    {
        try
        {
            JobApplication newJob = new()
            {
                JobTitle = "Help Desk Technician",
                CompanyName = "NorthStar Systems",
                Location = "Hamilton, ON",
                Stage = "Wishlist",
                SalaryInfo = "55000 - 65000",
                SourcePlatform = "Manual Test",
                CategoryLabel = "IT Jobs",
                Description = "Sample saved job used for testing the tracker list.",
                Notes = "Added during testing."
            };

            await App.JobApplicationRepo.AddAsync(newJob);
            await LoadJobsAsync();

            await DisplayAlert("Success", "Sample job added successfully.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error Saving Job", ex.Message, "OK");
        }
    }

    private async void BtnGoToManualEntry_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ManualJobEntryPageTab");
    }

    private async void CvSavedJobs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        try
        {
            if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
                return;

            JobApplication? selectedJob = e.CurrentSelection[0] as JobApplication;

            if (selectedJob == null)
                return;

            ((CollectionView)sender).SelectedItem = null;

            await Shell.Current.GoToAsync(
                $"{nameof(SavedJobDetailPage)}?JobApplicationId={selectedJob.JobApplicationId}");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Navigation Error", ex.Message, "OK");
        }
    }
}