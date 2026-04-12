namespace CareerFlow;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(SavedJobsPage), typeof(SavedJobsPage));
        Routing.RegisterRoute(nameof(RemindersPage), typeof(RemindersPage));
        Routing.RegisterRoute(nameof(ManualJobEntryPage), typeof(ManualJobEntryPage));
        Routing.RegisterRoute(nameof(JobDetailPage), typeof(JobDetailPage));
        Routing.RegisterRoute(nameof(SavedJobDetailPage), typeof(SavedJobDetailPage));
    }
}