using CICD.Models;

namespace CICD.Services
{
    public static class DashboardService
    {
        public static DashboardMetrics GetMetrics()
        {
            var builds = BuildService.GetAllBuilds();
            var recentBuilds = builds.Take(10).ToList();

            return new DashboardMetrics
            {
                TotalPipelines = 24,
                SuccessfulBuilds = builds.Count(b => b.Status == BuildStatus.Success),
                FailedBuilds = builds.Count(b => b.Status == BuildStatus.Failed),
                PendingJobs = builds.Count(b => b.Status == BuildStatus.Queued),
                TestsPassed = builds.Where(b => b.Status == BuildStatus.Success).Sum(b => b.TestsPassed),
                DeploymentsCompleted = 42,
                RecentBuilds = recentBuilds,
                RecentActivity = GetRecentActivity(builds),
                BuildTrend = BuildService.GetBuildTrend(),
                EnvironmentHealthStatus = GetEnvironmentHealth()
            };
        }

        private static List<ActivityEvent> GetRecentActivity(List<Build> builds)
        {
            var activities = new List<ActivityEvent>();

            foreach (var build in builds.Take(10))
            {
                string icon, iconClass, title;

                switch (build.Status)
                {
                    case BuildStatus.Success:
                        icon = "fa-check";
                        iconClass = "success";
                        title = $"Build #{build.Id} completed successfully";
                        break;
                    case BuildStatus.Failed:
                        icon = "fa-times";
                        iconClass = "danger";
                        title = $"Build #{build.Id} failed";
                        break;
                    case BuildStatus.Running:
                        icon = "fa-play";
                        iconClass = "info";
                        title = $"Build #{build.Id} is running";
                        break;
                    default:
                        icon = "fa-clock";
                        iconClass = "warning";
                        title = $"Build #{build.Id} queued";
                        break;
                }

                activities.Add(new ActivityEvent
                {
                    Timestamp = build.QueuedAt,
                    Icon = icon,
                    IconClass = iconClass,
                    Title = title,
                    Meta = $"by {build.TriggeredBy} • {build.Branch}"
                });
            }

            return activities;
        }

        private static List<EnvironmentHealth> GetEnvironmentHealth()
        {
            return new List<EnvironmentHealth>
            {
                new() { Environment = DeploymentEnvironment.Production, Status = "online", UptimePercentage = 99.9, ResponseTimeMs = 120, LastDeployment = DateTime.Now.AddHours(-2), CurrentVersion = "v2.1.4" },
                new() { Environment = DeploymentEnvironment.Staging, Status = "warning", UptimePercentage = 98.2, ResponseTimeMs = 340, LastDeployment = DateTime.Now.AddMinutes(-30), CurrentVersion = "v2.1.5-rc1" },
                new() { Environment = DeploymentEnvironment.QA, Status = "online", UptimePercentage = 99.5, ResponseTimeMs = 89, LastDeployment = DateTime.Now.AddHours(-4), CurrentVersion = "v2.1.3" },
                new() { Environment = DeploymentEnvironment.Development, Status = "offline", UptimePercentage = 95.1, ResponseTimeMs = 0, LastDeployment = DateTime.Now.AddDays(-1), CurrentVersion = "v2.2.0-dev" }
            };
        }
    }
}