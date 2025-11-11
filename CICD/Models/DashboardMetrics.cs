namespace CICD.Models
{
    public class DashboardMetrics
    {
        public int TotalPipelines { get; set; }
        public int SuccessfulBuilds { get; set; }
        public int FailedBuilds { get; set; }
        public int PendingJobs { get; set; }
        public int TestsPassed { get; set; }
        public int DeploymentsCompleted { get; set; }
        public List<Build> RecentBuilds { get; set; } = new();
        public List<ActivityEvent> RecentActivity { get; set; } = new();
        public Dictionary<string, int> BuildTrend { get; set; } = new();
        public List<EnvironmentHealth> EnvironmentHealthStatus { get; set; } = new();
    }

    public class ActivityEvent
    {
        public DateTime Timestamp { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Meta { get; set; } = string.Empty;
        public string TimeAgo => GetTimeAgo(Timestamp);

        private static string GetTimeAgo(DateTime timestamp)
        {
            var span = DateTime.Now - timestamp;
            if (span.TotalMinutes < 1) return "just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} minutes ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} hours ago";
            return $"{(int)span.TotalDays} days ago";
        }
    }

    public class EnvironmentHealth
    {
        public DeploymentEnvironment Environment { get; set; }
        public string Status { get; set; } = "online"; // online, warning, offline
        public double UptimePercentage { get; set; }
        public int ResponseTimeMs { get; set; }
        public DateTime? LastDeployment { get; set; }
        public string CurrentVersion { get; set; } = string.Empty;
    }
}