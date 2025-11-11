namespace CICD.Models
{
    public class Pipeline
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Repository { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int TotalBuilds { get; set; }
        public int SuccessfulBuilds { get; set; }
        public int FailedBuilds { get; set; }
        public double SuccessRate => TotalBuilds > 0 ? (double)SuccessfulBuilds / TotalBuilds * 100 : 0;
    }
}
