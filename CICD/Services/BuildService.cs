using CICD.Models;
using BuildStatus = CICD.Models.BuildStatus;

namespace CICD.Services
{
    public static class BuildService
    {
        private static readonly List<Build> _builds = new();
        private static readonly object _lock = new();
        private static int _nextId = 1;

        static BuildService()
        {
            InitializeHistoricalData();
        }

        private static void InitializeHistoricalData()
        {
            // Generate 50 historical builds
            var now = DateTime.Now;
            for (int i = 0; i < 50; i++)
            {
                var status = DataGeneratorService.GenerateRandomBuildStatus();
                var queuedAt = now.AddDays(-i).AddHours(DataGeneratorService.GenerateRandomDuration(0, 24).Hours);
                var startedAt = queuedAt.AddMinutes(DataGeneratorService.GenerateRandomDuration(1, 5).Minutes   );
                var duration = DataGeneratorService.GenerateRandomDuration();
                var completedAt = startedAt.Add(duration);

                DataGeneratorService.GenerateTestResults(status, out int passed, out int failed, out int skipped);

                var build = new Build
                {
                    Id = _nextId++,
                    PipelineId = Random.Shared.Next(1, 5),
                    PipelineName = $"Pipeline {Random.Shared.Next(1, 5)}",
                    Status = status,
                    CommitHash = DataGeneratorService.GenerateCommitHash(),
                    CommitMessage = DataGeneratorService.GetRandomCommitMessage(),
                    Branch = DataGeneratorService.GetRandomBranch(),
                    TriggeredBy = DataGeneratorService.GetRandomDeveloper(),
                    QueuedAt = queuedAt,
                    StartedAt = startedAt,
                    CompletedAt = completedAt,
                    Progress = 100,
                    TestsPassed = passed,
                    TestsFailed = failed,
                    TestsSkipped = skipped,
                    Logs = DataGeneratorService.GenerateBuildLogs(status)
                };

                _builds.Add(build);
            }

            // Add some queued/running builds
            AddQueuedBuild();
            AddRunningBuild();
        }

        private static void AddQueuedBuild()
        {
            var build = new Build
            {
                Id = _nextId++,
                PipelineId = 1,
                PipelineName = "Frontend Build",
                Status = BuildStatus.Queued,
                CommitHash = DataGeneratorService.GenerateCommitHash(),
                CommitMessage = DataGeneratorService.GetRandomCommitMessage(),
                Branch = "main",
                TriggeredBy = DataGeneratorService.GetRandomDeveloper(),
                QueuedAt = DateTime.Now,
                Progress = 0
            };
            lock (_lock) { _builds.Add(build); }
        }

        private static void AddRunningBuild()
        {
            DataGeneratorService.GenerateTestResults(BuildStatus.Running, out int passed, out int failed, out int skipped);

            var build = new Build
            {
                Id = _nextId++,
                PipelineId = 2,
                PipelineName = "Backend API",
                Status = BuildStatus.Running,
                CommitHash = DataGeneratorService.GenerateCommitHash(),
                CommitMessage = DataGeneratorService.GetRandomCommitMessage(),
                Branch = "develop",
                TriggeredBy = DataGeneratorService.GetRandomDeveloper(),
                QueuedAt = DateTime.Now.AddMinutes(-5),
                StartedAt = DateTime.Now.AddMinutes(-4),
                Progress = 65,
                TestsPassed = passed,
                TestsFailed = failed,
                Logs = DataGeneratorService.GenerateBuildLogs(BuildStatus.Running)
            };
            lock (_lock) { _builds.Add(build); }
        }

        public static List<Build> GetAllBuilds()
        {
            lock (_lock)
            {
                return _builds.OrderByDescending(b => b.QueuedAt).ToList();
            }
        }

        public static List<Build> GetRecentBuilds(int count = 10)
        {
            lock (_lock)
            {
                return _builds.OrderByDescending(b => b.QueuedAt).Take(count).ToList();
            }
        }

        public static Build? GetBuildById(int id)
        {
            lock (_lock)
            {
                return _builds.FirstOrDefault(b => b.Id == id);
            }
        }

        public static Build TriggerBuild(int pipelineId, string branch, string triggeredBy)
        {
            var build = new Build
            {
                Id = _nextId++,
                PipelineId = pipelineId,
                PipelineName = $"Pipeline {pipelineId}",
                Status = BuildStatus.Queued,
                CommitHash = DataGeneratorService.GenerateCommitHash(),
                CommitMessage = DataGeneratorService.GetRandomCommitMessage(),
                Branch = branch,
                TriggeredBy = triggeredBy,
                QueuedAt = DateTime.Now,
                Progress = 0
            };

            lock (_lock) { _builds.Add(build); }

            // Simulate build execution in background
            Task.Run(() => SimulateBuildExecution(build.Id));

            return build;
        }

        private static async void SimulateBuildExecution(int buildId)
        {
            await Task.Delay(2000); // Wait 2 seconds

            Build? build;
            lock (_lock)
            {
                build = _builds.FirstOrDefault(b => b.Id == buildId);
                if (build == null) return;

                build.Status = BuildStatus.Running;
                build.StartedAt = DateTime.Now;
            }

            // Simulate progress
            for (int progress = 10; progress <= 100; progress += 10)
            {
                await Task.Delay(Random.Shared.Next(1000, 3000));
                lock (_lock)
                {
                    if (build != null) build.Progress = progress;
                }
            }

            // Complete build
            lock (_lock)
            {
                if (build != null)
                {
                    build.Status = DataGeneratorService.GenerateRandomBuildStatus();
                    build.CompletedAt = DateTime.Now;
                    build.Progress = 100;
                    DataGeneratorService.GenerateTestResults(build.Status, out int passed, out int failed, out int skipped);
                    build.TestsPassed = passed;
                    build.TestsFailed = failed;
                    build.TestsSkipped = skipped;
                    build.Logs = DataGeneratorService.GenerateBuildLogs(build.Status);
                }
            }
        }

        public static Dictionary<string, int> GetBuildTrend(int days = 7)
        {
            var trend = new Dictionary<string, int>();
            var now = DateTime.Now;

            for (int i = days - 1; i >= 0; i--)
            {
                var date = now.AddDays(-i);
                var dayName = date.ToString("ddd");
                var count = _builds.Count(b => b.QueuedAt.Date == date.Date && b.Status == BuildStatus.Success);
                trend[dayName] = count;
            }

            return trend;
        }
    }
}