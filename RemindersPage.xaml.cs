using CareerFlow.Models;

namespace CareerFlow;

public partial class RemindersPage : ContentPage
{
    public RemindersPage()
    {
        InitializeComponent();
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await LoadRemindersAsync();
    }

    private async Task LoadRemindersAsync()
    {
        try
        {
            List<JobApplication> reminderJobs = await App.JobApplicationRepo.GetJobsWithRemindersAsync();

            cvReminders.ItemsSource = reminderJobs;
            emptyStateCard.IsVisible = reminderJobs.Count == 0;
            cvReminders.IsVisible = reminderJobs.Count > 0;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Load Error", ex.Message, "OK");
        }
    }

    private async void CvReminders_SelectionChanged(object sender, SelectionChangedEventArgs e)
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