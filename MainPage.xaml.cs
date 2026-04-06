namespace CareerFlow;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void BtnJobSearch_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(JobSearchPage));
    }

    private async void BtnSavedJobs_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SavedJobsPage));
    }

    private async void BtnManualJobEntry_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ManualJobEntryPage));
    }

    private async void BtnReminders_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RemindersPage));
    }
}