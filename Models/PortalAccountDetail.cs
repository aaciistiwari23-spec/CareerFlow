using SQLite;

namespace CareerFlow.Models
{
    public class PortalAccountDetail
    {
        [PrimaryKey, AutoIncrement]
        public int PortalAccountDetailId { get; set; }

        public int JobApplicationId { get; set; }
        public string PortalName { get; set; } = string.Empty;
        public string AccountEmailOrUsername { get; set; } = string.Empty;
        public string PortalUrl { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}