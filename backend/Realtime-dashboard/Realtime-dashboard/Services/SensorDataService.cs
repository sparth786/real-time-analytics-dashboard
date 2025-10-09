using Realtime_dashboard.DTOs;
using Realtime_dashboard.Models;
using System.Collections.Concurrent;

namespace Realtime_dashboard.Services
{
    public interface ISensorDataService
    {
        void AddData(SensorData sensorData);
        List<SensorData> GetAllData();
        List<SensorData> GetLastMinuteData();
        SensorStatsDTO GetLastMinuteStats();
        List<SensorAlertDTO> GetLastMinuteAlerts();
        public void PurgeOldData();
    }

    public class SensorDataService : ISensorDataService
    {
        private readonly ConcurrentQueue<SensorData> _dataQueue = new();
        private readonly TimeSpan _dataRetention = TimeSpan.FromHours(24);
        private const double AnomalyThreshold = 95;

        public void AddData(SensorData sensorData)
        {
            _dataQueue.Enqueue(sensorData);
        }

        public List<SensorData> GetAllData()
        {
            return _dataQueue.ToList();
        }

        public List<SensorData> GetLastMinuteData()
        {
            var cutoff = DateTime.UtcNow.AddMinutes(-1);
            return _dataQueue.Where(d => d.Timestamp >= cutoff).ToList();
        }

        public SensorStatsDTO GetLastMinuteStats()
        {
            var cutoff = DateTime.UtcNow.AddMinutes(-1);
            var data = _dataQueue.Where(d => d.Timestamp >= cutoff).Select(d => d.Value).ToList();

            bool hasData = data.Count > 0;

            return new SensorStatsDTO
            {
                Count = data.Count,
                Avg = hasData ? data.Average() : 0,
                Max = hasData ? data.Max() : 0,
                Min = hasData ? data.Min() : 0
            };
        }

        public List<SensorAlertDTO> GetLastMinuteAlerts()
        {
            var lastMiniteAlert = GetLastMinuteData()
                .Where(d => d.Value > AnomalyThreshold)
                .Select(d => new SensorAlertDTO
                {
                    SensorId = d.SensorId,
                    Value = d.Value,
                    Timestamp = d.Timestamp,
                    Message = $"Sensor {d.SensorId} exceeded threshold of {AnomalyThreshold}"
                })
                .ToList();

            return lastMiniteAlert;
        }

        public void PurgeOldData()
        {
            var cutoff = DateTime.UtcNow - _dataRetention;
            while (_dataQueue.TryPeek(out var oldest) && oldest.Timestamp < cutoff)
            {
                _dataQueue.TryDequeue(out _);
            }
        }
    }
}
