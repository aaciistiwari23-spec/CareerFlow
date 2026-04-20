using CareerFlow.Models;
using CareerFlow.Utilities;

namespace CareerFlow;

[QueryProperty(nameof(JobApplicationId), "JobApplicationId")]
public partial class SavedJobDetailPage : ContentPage
{
    private int _jobApplicationId;
    private JobApplication? _currentJob;

    public string JobApplicationId
    {
        set
        {
            if (int.TryParse(value, out int id))
            {
                _jobApplicationId = id;
            }
        }
    }

    public SavedJobDetailPage()
    {
        InitializeComponent();
        LoadStages();
    }

    private void LoadStages()
    {
        pkStage.ItemsSource = ApplicationStages.StageList;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await LoadJobAsync();
    }

    private async Task LoadJobAsync()
    {
        try
        {
            _currentJob = await App.JobApplicationRepo.GetByIdAsync(_jobApplicationId);

            if (_currentJob == null)
            {
                await DisplayAlert("Not Found", "The selected job could not be found.", "OK");
                return;
            }

            txtJobTitle.Text = _currentJob.JobTitle;
            txtCompanyName.Text = _currentJob.CompanyName;
            txtLocation.Text = _currentJob.Location;
            txtSalaryInfo.Text = _currentJob.SalaryInfo;
            txtJobUrl.Text = _currentJob.JobUrl;
            txtDescription.Text = _currentJob.Description ?? "";
            txtNotes.Text = _currentJob.Notes;

            txtReminderNote.Text = _currentJob.ReminderNote;
            txtInterviewNotes.Text = _currentJob.InterviewNotes;

            txtPortalName.Text = _currentJob.PortalName;
            txtPortalUsernameOrEmail.Text = _currentJob.PortalUsernameOrEmail;
            txtPortalUrl.Text = _currentJob.PortalUrl;

            txtResumeDisplayName.Text = _currentJob.ResumeDisplayName;
            txtResumeFileName.Text = _currentJob.ResumeFileName;

            if (_currentJob.ReminderDate.HasValue)
            {
                dpReminderDate.Date = _currentJob.ReminderDate.Value;
            }
            else
            {
                dpReminderDate.Date = DateTime.Today;
            }

            int stageIndex = ApplicationStages.StageList.IndexOf(_currentJob.Stage);
            pkStage.SelectedIndex = stageIndex >= 0 ? stageIndex : 0;

            UpdateStageBadge(_currentJob.Stage);
            UpdateReminderSummary();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Load Error", ex.Message, "OK");
        }
    }

    private void UpdateStageBadge(string? stage)
    {
        string value = stage ?? "Wishlist";
        lblStageBadge.Text = value;

        switch (value)
        {
            case "Wishlist":
                brdStageBadge.BackgroundColor = Color.FromArgb("#E0E7FF");
                lblStageBadge.TextColor = Color.FromArgb("#3730A3");
                break;
            case "Ready to Apply":
                brdStageBadge.BackgroundColor = Color.FromArgb("#DBEAFE");
                lblStageBadge.TextColor = Color.FromArgb("#1D4ED8");
                break;
            case "Applied":
                brdStageBadge.BackgroundColor = Color.FromArgb("#DCFCE7");
                lblStageBadge.TextColor = Color.FromArgb("#166534");
                break;
            case "Follow-Up Pending":
                brdStageBadge.BackgroundColor = Color.FromArgb("#FEF3C7");
                lblStageBadge.TextColor = Color.FromArgb("#92400E");
                break;
            case "Interview Scheduled":
                brdStageBadge.BackgroundColor = Color.FromArgb("#FCE7F3");
                lblStageBadge.TextColor = Color.FromArgb("#9D174D");
                break;
            case "Interview Completed":
                brdStageBadge.BackgroundColor = Color.FromArgb("#EDE9FE");
                lblStageBadge.TextColor = Color.FromArgb("#5B21B6");
                break;
            case "Offer Received":
                brdStageBadge.BackgroundColor = Color.FromArgb("#D1FAE5");
                lblStageBadge.TextColor = Color.FromArgb("#065F46");
                break;
            case "Rejected":
                brdStageBadge.BackgroundColor = Color.FromArgb("#FEE2E2");
                lblStageBadge.TextColor = Color.FromArgb("#991B1B");
                break;
            case "Onboarding":
                brdStageBadge.BackgroundColor = Color.FromArgb("#CCFBF1");
                lblStageBadge.TextColor = Color.FromArgb("#115E59");
                break;
            case "Archived":
                brdStageBadge.BackgroundColor = Color.FromArgb("#E5E7EB");
                lblStageBadge.TextColor = Color.FromArgb("#374151");
                break;
            default:
                brdStageBadge.BackgroundColor = Color.FromArgb("#E0E7FF");
                lblStageBadge.TextColor = Color.FromArgb("#3730A3");
                break;
        }
    }

    private void UpdateReminderSummary()
    {
        bool hasReminderNote = !string.IsNullOrWhiteSpace(txtReminderNote.Text);
        bool hasReminderDate = dpReminderDate.Date != DateTime.Today;

        if (!hasReminderDate && !hasReminderNote)
        {
            lblReminderDateSummary.Text = "No reminder set";
            lblReminderNoteSummary.Text = "";
            brdReminderSummary.BackgroundColor = Color.FromArgb("#F8FAFC");
            return;
        }

        lblReminderDateSummary.Text = $"Reminder date: {dpReminderDate.Date:yyyy-MM-dd}";
        lblReminderNoteSummary.Text = hasReminderNote ? txtReminderNote.Text : "No reminder note";
        brdReminderSummary.BackgroundColor = Color.FromArgb("#FEF3C7");
    }

    private void PkStage_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string selectedStage = pkStage.SelectedItem?.ToString() ?? "Wishlist";
        UpdateStageBadge(selectedStage);
    }

    private void ReminderControls_Changed(object? sender, EventArgs e)
    {
        UpdateReminderSummary();
    }

    private async void BtnSaveChanges_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (_currentJob == null)
            {
                await DisplayAlert("Error", "No job is loaded.", "OK");
                return;
            }

            string jobTitle = txtJobTitle.Text?.Trim() ?? "";
            string companyName = txtCompanyName.Text?.Trim() ?? "";
            string portalUrl = txtPortalUrl.Text?.Trim() ?? "";
            string selectedStage = pkStage.SelectedItem?.ToString() ?? "Wishlist";
            string reminderNote = txtReminderNote.Text?.Trim() ?? "";
            string interviewNotes = txtInterviewNotes.Text?.Trim() ?? "";

            bool reminderDateChanged = dpReminderDate.Date != DateTime.Today ||
                                       !string.IsNullOrWhiteSpace(reminderNote);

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

            if (!string.IsNullOrWhiteSpace(portalUrl) &&
                !Uri.TryCreate(portalUrl, UriKind.Absolute, out _))
            {
                await DisplayAlert("Validation", "Portal URL must be a valid absolute URL.", "OK");
                return;
            }

            if (reminderDateChanged && string.IsNullOrWhiteSpace(reminderNote))
            {
                await DisplayAlert("Validation", "Please enter a reminder note when using a reminder date.", "OK");
                return;
            }

            if (selectedStage == "Interview Scheduled" &&
                string.IsNullOrWhiteSpace(interviewNotes) &&
                !reminderDateChanged)
            {
                await DisplayAlert("Validation", "For Interview Scheduled, add interview notes or a reminder date.", "OK");
                return;
            }

            _currentJob.JobTitle = jobTitle;
            _currentJob.CompanyName = companyName;
            _currentJob.Location = txtLocation.Text?.Trim() ?? "";
            _currentJob.SalaryInfo = txtSalaryInfo.Text?.Trim() ?? "";
            _currentJob.Stage = selectedStage;
            _currentJob.JobUrl = txtJobUrl.Text?.Trim() ?? "";
            _currentJob.Description = txtDescription.Text ?? "";
            _currentJob.Notes = txtNotes.Text?.Trim() ?? "";

            _currentJob.ReminderDate = reminderDateChanged ? dpReminderDate.Date : null;
            _currentJob.ReminderNote = reminderNote;
            _currentJob.InterviewNotes = interviewNotes;

            _currentJob.PortalName = txtPortalName.Text?.Trim() ?? "";
            _currentJob.PortalUsernameOrEmail = txtPortalUsernameOrEmail.Text?.Trim() ?? "";
            _currentJob.PortalUrl = portalUrl;

            _currentJob.ResumeDisplayName = txtResumeDisplayName.Text?.Trim() ?? "";
            _currentJob.ResumeFileName = txtResumeFileName.Text?.Trim() ?? "";

            if (selectedStage == "Applied" && !_currentJob.DateApplied.HasValue)
            {
                _currentJob.DateApplied = DateTime.Now;
            }

            await App.JobApplicationRepo.UpdateAsync(_currentJob);

            UpdateStageBadge(selectedStage);
            UpdateReminderSummary();

            await DisplayAlert("Success", "Job updated successfully.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Save Error", ex.Message, "OK");
        }
    }

    private async void BtnDeleteJob_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (_currentJob == null)
            {
                await DisplayAlert("Error", "No job is loaded.", "OK");
                return;
            }

            bool confirm = await DisplayAlert(
                "Delete Job",
                "Are you sure you want to delete this saved job?",
                "Yes",
                "No");

            if (!confirm)
                return;

            await App.JobApplicationRepo.DeleteAsync(_currentJob.JobApplicationId);

            await DisplayAlert("Deleted", "The job was deleted successfully.", "OK");
            await Shell.Current.GoToAsync("//SavedJobsPageTab");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Delete Error", ex.Message, "OK");
        }
    }
}