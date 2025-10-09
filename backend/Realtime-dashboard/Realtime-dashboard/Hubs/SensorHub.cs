using Microsoft.AspNetCore.SignalR;
using Realtime_dashboard.Models;

namespace Realtime_dashboard.Hubs
{
    public class SensorHub : Hub
    {
        public async Task SendSensorData(SensorData data)
        {
            await Clients.All.SendAsync("ReceiveSensorData", data);
        }
    }
}
