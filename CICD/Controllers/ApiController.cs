using CICD.Models;
using CICD.Services;
using Microsoft.AspNetCore.Mvc;

namespace CICD.Controllers
{
    [Route("api")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        [HttpGet("dashboard")]
        public ActionResult<DashboardMetrics> GetDashboard()
        {
            var metrics = DashboardService.GetMetrics();
            return Ok(metrics);
        }

        [HttpGet("builds")]
        public ActionResult<List<Build>> GetBuilds()
        {
            var builds = BuildService.GetAllBuilds();
            return Ok(builds);
        }

        [HttpGet("builds/{id}")]
        public ActionResult<Build> GetBuild(int id)
        {
            var build = BuildService.GetBuildById(id);
            if (build == null)
                return NotFound();

            return Ok(build);
        }

        [HttpPost("builds/trigger")]
        public ActionResult<Build> TriggerBuild([FromBody] TriggerBuildRequest request)
        {
            var build = BuildService.TriggerBuild(
                request.PipelineId,
                request.Branch,
                request.TriggeredBy
            );

            return Ok(build);
        }

        [HttpGet("builds/trend")]
        public ActionResult<Dictionary<string, int>> GetBuildTrend([FromQuery] int days = 7)
        {
            var trend = BuildService.GetBuildTrend(days);
            return Ok(trend);
        }
    }

    public class TriggerBuildRequest
    {
        public int PipelineId { get; set; }
        public string Branch { get; set; } = "main";
        public string TriggeredBy { get; set; } = "user";
    }
}