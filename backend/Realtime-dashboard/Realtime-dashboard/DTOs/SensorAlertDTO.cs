namespace Realtime_dashboard.DTOs
{
    public class SensorAlertDTO
    {
        public string SensorId { get; set; } = string.Empty;
        public double Value { get; set; }
        public DateTime Timestamp { get; set; }
        public string Message { get; set; } = "Sensor value exceeded threshold";
    }
}
