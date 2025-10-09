using Microsoft.AspNetCore.SignalR;
using Realtime_dashboard.Hubs;
using Realtime_dashboard.Models;
using Realtime_dashboard.Services;

namespace Realtime_dashboard.BackgroundServices
{
    public class SensorSimulator : BackgroundService
    {
        private readonly ISensorDataService _dataService;
        private readonly IHubContext<SensorHub> _hubContext;
        private readonly Random _random = new();

        public SensorSimulator(ISensorDataService dataService, IHubContext<SensorHub> hubContext)
        {
            _dataService = dataService;
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var batch = new List<SensorData>();

                // Generate 1000 sensor readings
                for (int i = 0; i < 1000; i++)
                {
                    var sensorData = new SensorData
                    {
                        SensorId = $"Sensor-{_random.Next(1, 101)}",
                        Value = _random.NextDouble() * 100,
                        Timestamp = DateTime.UtcNow
                    };

                    _dataService.AddData(sensorData);
                    batch.Add(sensorData);
                }

                // Send batch to all WebSocket clients
                await _hubContext.Clients.All.SendAsync("ReceiveSensorDataBatch", batch, stoppingToken);

                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
