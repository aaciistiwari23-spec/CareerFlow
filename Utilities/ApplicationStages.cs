namespace CareerFlow.Utilities
{
    public static class ApplicationStages
    {
        public static List<string> StageList => new()
        {
            "Wishlist",
            "Ready to Apply",
            "Applied",
            "Follow-Up Pending",
            "Interview Scheduled",
            "Interview Completed",
            "Offer Received",
            "Rejected",
            "Onboarding",
            "Archived"
        };
    }
}