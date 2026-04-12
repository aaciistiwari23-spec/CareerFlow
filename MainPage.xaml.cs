namespace CareerFlow;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void BtnJobSearch_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//JobSearchPage");
    }

    private async void BtnSavedJobs_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SavedJobsPageTab");
    }

    private async void BtnManualJobEntry_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ManualJobEntryPageTab");
    }

    private async void BtnReminders_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//RemindersPageTab");
    }
}