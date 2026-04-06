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
                Notes = "Added during Week 1 SQLite testing."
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
}