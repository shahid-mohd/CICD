using CICD.Models; // Add this at the top if BuildStatus and BuildLog are in CICD.Models

namespace CICD.Services
{
    public static class DataGeneratorService
    {
        private static readonly Random _random = new();
        
        private static readonly string[] _commitMessages = new[]
        {
            "feat: add user authentication module",
            "fix: resolve database connection timeout",
            "test: update unit test coverage",
            "refactor: optimize database queries",
            "docs: update API documentation",
            "chore: update dependencies",
            "style: fix code formatting",
            "perf: improve query performance",
            "fix: resolve memory leak in service",
            "feat: implement new dashboard features"
        };

        private static readonly string[] _developers = new[]
        {
            "john.doe",      // Change "john.doe" to your desired name
            "jane.smith",
            "mike.wilson",
            "sarah.johnson",
            "alex.brown"     // Change "alex.brown" to your desired name
        };

        private static readonly string[] _branches = new[]
        {
            "main",
            "develop",
            "feature/auth",
            "feature/payment-gateway",
            "bugfix/database-timeout",
            "release/v2.1.0"
        };

        public static string GenerateCommitHash()
        {
            const string chars = "abcdef0123456789";
            return new string(Enumerable.Range(0, 8)
                .Select(_ => chars[_random.Next(chars.Length)])
                .ToArray());
        }

        public static string GetRandomCommitMessage()
        {
            return _commitMessages[_random.Next(_commitMessages.Length)];
        }

        public static string GetRandomDeveloper()
        {
            return _developers[_random.Next(_developers.Length)];
        }

        public static string GetRandomBranch()
        {
            return _branches[_random.Next(_branches.Length)];
        }

        public static BuildStatus GenerateRandomBuildStatus()
        {
            // 75% success rate, 20% failed, 5% other
            var roll = _random.Next(100);
            if (roll < 75) return BuildStatus.Success;
            if (roll < 95) return BuildStatus.Failed;
            return BuildStatus.Cancelled;
        }

        public static TimeSpan GenerateRandomDuration(int minMinutes = 2, int maxMinutes = 10)
        {
            return TimeSpan.FromMinutes(_random.Next(minMinutes, maxMinutes)) 
                   + TimeSpan.FromSeconds(_random.Next(60));
        }

        public static List<BuildLog> GenerateBuildLogs(BuildStatus status)
        {
            var logs = new List<BuildLog>
            {
                new() { Timestamp = DateTime.Now.AddMinutes(-5), Level = "INFO", Message = "Starting build process..." },
                new() { Timestamp = DateTime.Now.AddMinutes(-4.5), Level = "INFO", Message = "Fetching dependencies..." },
                new() { Timestamp = DateTime.Now.AddMinutes(-4), Level = "INFO", Message = "Installing npm packages..." },
                new() { Timestamp = DateTime.Now.AddMinutes(-3), Level = "INFO", Message = "Running unit tests..." }
            };

            if (status == BuildStatus.Success)
            {
                logs.Add(new() { Timestamp = DateTime.Now.AddMinutes(-2), Level = "SUCCESS", Message = "All tests passed (1247/1247)" });
                logs.Add(new() { Timestamp = DateTime.Now.AddMinutes(-1.5), Level = "INFO", Message = "Building production bundle..." });
                logs.Add(new() { Timestamp = DateTime.Now.AddMinutes(-1), Level = "SUCCESS", Message = "Build completed successfully" });
            }
            else if (status == BuildStatus.Failed)
            {
                logs.Add(new() { Timestamp = DateTime.Now.AddMinutes(-2), Level = "ERROR", Message = "Tests failed (12/1247)" });
                logs.Add(new() { Timestamp = DateTime.Now.AddMinutes(-1), Level = "ERROR", Message = "Build failed" });
            }

            return logs;
        }

        public static void GenerateTestResults(BuildStatus status, out int passed, out int failed, out int skipped)
        {
            var total = _random.Next(800, 1500);
            if (status == BuildStatus.Success)
            {
                passed = total - _random.Next(0, 5);
                failed = 0;
                skipped = total - passed;
            }
            else
            {
                failed = _random.Next(5, 50);
                passed = total - failed - _random.Next(0, 10);
                skipped = total - passed - failed;
            }
        }
    }
}