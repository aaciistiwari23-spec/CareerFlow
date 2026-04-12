namespace CareerFlow;

public partial class RemindersPage : ContentPage
{
    public RemindersPage()
    {
        InitializeComponent();
    }

    private async void BtnGoToSavedJobs_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SavedJobsPageTab");
    }
}