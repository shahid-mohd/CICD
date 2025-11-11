namespace CICD.Models
{
    public enum DeploymentEnvironment
    {
        Development,
        QA,
        Staging,
        Production
    }

    public enum DeploymentStatus
    {
        Pending,
        InProgress,
        Success,
        Failed,
        RolledBack
    }

    public class Deployment
    {
        public int Id { get; set; }
        public int BuildId { get; set; }
        public DeploymentEnvironment Environment { get; set; }
        public DeploymentStatus Status { get; set; }
        public DateTime DeployedAt { get; set; }
        public string DeployedBy { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public TimeSpan Duration { get; set; }
        public string Strategy { get; set; } = "Rolling"; // Rolling, Blue/Green, Canary
    }
}