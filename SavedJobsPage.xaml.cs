using CareerFlow.Models;

namespace CareerFlow;

public partial class SavedJobsPage : ContentPage
{
    private List<JobApplication> _allJobs = new();

    public SavedJobsPage()
    {
        InitializeComponent();
        pkStageFilter.SelectedIndex = 0;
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
            _allJobs = await App.JobApplicationRepo.GetAllAsync();
            ApplyFilters();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error Loading Jobs", ex.Message, "OK");
        }
    }

    private void ApplyFilters()
    {
        string searchText = txtSearchSavedJobs.Text?.Trim().ToLower() ?? "";
        string selectedStage = pkStageFilter.SelectedItem?.ToString() ?? "All";

        IEnumerable<JobApplication> filtered = _allJobs;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            filtered = filtered.Where(j =>
                (j.JobTitle?.ToLower().Contains(searchText) ?? false) ||
                (j.CompanyName?.ToLower().Contains(searchText) ?? false));
        }

        if (selectedStage != "All")
        {
            filtered = filtered.Where(j => j.Stage == selectedStage);
        }

        List<JobApplication> result = filtered.ToList();

        cvSavedJobs.ItemsSource = result;
        emptyStateCard.IsVisible = result.Count == 0;
        cvSavedJobs.IsVisible = result.Count > 0;
    }

    private void FilterControls_Changed(object? sender, EventArgs e)
    {
        ApplyFilters();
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
                Stage = "Follow-Up Pending",
                SalaryInfo = "55000 - 65000",
                SourcePlatform = "Manual Test",
                CategoryLabel = "IT Jobs",
                Description = "Sample saved job used for testing the tracker list.",
                ReminderDate = DateTime.Today.AddDays(3),
                ReminderNote = "Follow up on application status by email.",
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