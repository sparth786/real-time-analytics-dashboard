using Microsoft.AspNetCore.Mvc;
using Realtime_dashboard.DTOs;
using Realtime_dashboard.Models;
using Realtime_dashboard.Services;

namespace Realtime_dashboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorController : ControllerBase
    {
        private readonly ISensorDataService _dataService;

        public SensorController(ISensorDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet("statistics")]
        public ActionResult<SensorStatsDTO> GetStats()
        {
            var stats = _dataService.GetLastMinuteStats();
            return Ok(stats);
        }

        [HttpGet("alerts")]
        public ActionResult<List<SensorData>> GetAlerts()
        {
            var alerts = _dataService.GetLastMinuteAlerts();
            return Ok(alerts);
        }

        [HttpGet("latestData")]
        public ActionResult<List<SensorData>> GetLatestSensorData([FromQuery] int count = 1000)
        {
            var allData = _dataService.GetAllData();

            var latestData = allData
                .OrderByDescending(d => d.Timestamp)
                .Take(count)
                .OrderBy(d => d.Timestamp)
                .ToList();

            return Ok(latestData);
        }
    }
}
