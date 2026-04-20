using CareerFlow.Models;
using CareerFlow.Utilities;

namespace CareerFlow;

public partial class ManualJobEntryPage : ContentPage
{
    public ManualJobEntryPage()
    {
        InitializeComponent();
        LoadStages();
    }

    private void LoadStages()
    {
        pkStage.ItemsSource = ApplicationStages.StageList;
        pkStage.SelectedIndex = 0;
    }

    private async void BtnSaveJob_Clicked(object sender, EventArgs e)
    {
        try
        {
            string jobTitle = txtJobTitle.Text?.Trim() ?? "";
            string companyName = txtCompanyName.Text?.Trim() ?? "";
            string location = txtLocation.Text?.Trim() ?? "";
            string jobUrl = txtJobUrl.Text?.Trim() ?? "";
            string salaryInfo = txtSalaryInfo.Text?.Trim() ?? "";
            string notes = txtNotes.Text?.Trim() ?? "";
            string stage = pkStage.SelectedItem?.ToString() ?? "Wishlist";

            if (string.IsNullOrWhiteSpace(jobTitle))
            {
                await DisplayAlert("Validation", "Job Title is required.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(companyName))
            {
                await DisplayAlert("Validation", "Company Name is required.", "OK");
                return;
            }

            if (!string.IsNullOrWhiteSpace(jobUrl) &&
                !Uri.TryCreate(jobUrl, UriKind.Absolute, out _))
            {
                await DisplayAlert("Validation", "Job URL must be a valid absolute URL.", "OK");
                return;
            }

            JobApplication newJob = new()
            {
                JobTitle = jobTitle,
                CompanyName = companyName,
                Location = location,
                JobUrl = jobUrl,
                SalaryInfo = salaryInfo,
                Notes = notes,
                Stage = stage
            };

            if (stage == "Applied")
            {
                newJob.DateApplied = DateTime.Now;
            }

            await App.JobApplicationRepo.AddAsync(newJob);

            await DisplayAlert("Success", "Manual job saved successfully.", "OK");
            ClearForm();
            await Shell.Current.GoToAsync("//SavedJobsPageTab");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void BtnClear_Clicked(object sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        txtJobTitle.Text = string.Empty;
        txtCompanyName.Text = string.Empty;
        txtLocation.Text = string.Empty;
        txtJobUrl.Text = string.Empty;
        txtSalaryInfo.Text = string.Empty;
        txtNotes.Text = string.Empty;
        pkStage.SelectedIndex = 0;
    }
}