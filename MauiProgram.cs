using CareerFlow.Data;
using CareerFlow.Services;

namespace CareerFlow;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IJobApplicationRepository, JobApplicationRepository>();
        builder.Services.AddSingleton(new HttpClient());
        builder.Services.AddSingleton<IJobSearchService, JobSearchService>();
        builder.Services.AddTransient<JobSearchPage>();

        return builder.Build();
    }
}