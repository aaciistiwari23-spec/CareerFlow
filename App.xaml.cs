using CareerFlow.Data;
using CareerFlow.DTOs;

namespace CareerFlow
{
    public partial class App : Application
    {
        public static IJobApplicationRepository JobApplicationRepo { get; private set; } = default!;

        public static JobSearchResultDto? SelectedJobResult { get; set; }

        public App(IJobApplicationRepository jobApplicationRepository)
        {
            InitializeComponent();
            JobApplicationRepo = jobApplicationRepository;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}