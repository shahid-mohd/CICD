namespace CICD.Models
{
    public enum BuildStatus
    {
        Queued,
        Running,
        Success,
        Failed,
        Cancelled
    }

    public class Build
    {
        public int Id { get; set; }
        public int PipelineId { get; set; }
        public string PipelineName { get; set; } = string.Empty;
        public BuildStatus Status { get; set; }
        public string CommitHash { get; set; } = string.Empty;
        public string CommitMessage { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string TriggeredBy { get; set; } = string.Empty;
        public DateTime QueuedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int Progress { get; set; }
        public TimeSpan? Duration => CompletedAt.HasValue && StartedAt.HasValue
            ? CompletedAt.Value - StartedAt.Value
            : null;
        public int TestsPassed { get; set; }
        public int TestsFailed { get; set; }
        public int TestsSkipped { get; set; }
        public List<BuildLog> Logs { get; set; } = new();
    }

    public class BuildLog
    {
        public DateTime Timestamp { get; set; }
        public string Level { get; set; } = string.Empty; // INFO, SUCCESS, WARNING, ERROR
        public string Message { get; set; } = string.Empty;
    }
}