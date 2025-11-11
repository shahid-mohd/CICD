namespace CICD.Models
{
    public enum GitProvider
    {
        GitHub,
        GitLab,
        Bitbucket,
        AzureDevOps
    }

    public enum SyncStatus
    {
        Synced,
        Syncing,
        Error
    }

    public class Repository
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public GitProvider Provider { get; set; }
        public string Url { get; set; } = string.Empty;
        public string DefaultBranch { get; set; } = "main";
        public int Stars { get; set; }
        public int Branches { get; set; }
        public int Commits { get; set; }
        public SyncStatus SyncStatus { get; set; }
        public DateTime LastSync { get; set; }
        public bool WebhookActive { get; set; }
    }
}