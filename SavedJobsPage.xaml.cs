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
            cvSavedJobs.ItemsSource = await App.JobApplicationRepo.GetAllAsync();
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