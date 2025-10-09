using Realtime_dashboard.Services;

namespace Realtime_dashboard.BackgroundServices
{
    public class DataCleanupService : BackgroundService
    {
        private readonly ISensorDataService _sensorDataService;
        private readonly TimeSpan _cleanupInterval = TimeSpan.FromMinutes(1);

        public DataCleanupService(ISensorDataService sensorDataService)
        {
            _sensorDataService = sensorDataService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _sensorDataService.PurgeOldData();
                await Task.Delay(_cleanupInterval, stoppingToken);
            }
        }
    }
}
