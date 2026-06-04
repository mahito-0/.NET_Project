namespace BLL.DTOs
{
    public class AdminAnalyticsDTO
    {
        public int TotalJobs { get; set; }
        public int TotalWorkers { get; set; }
        public int TotalClients { get; set; }
        public decimal TotalEarnings { get; set; }
        public int TotalActiveJobs { get; set; }
        public int TotalCompletedJobs { get; set; }
        public int TotalPendingApplications { get; set; }
        public int TotalAcceptedApplications { get; set; }

        public Dictionary<string, int> JobsByMonth { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> UsersByRole { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, decimal> EarningsByDay { get; set; } = new Dictionary<string, decimal>();
    }
}
