import { useEffect, useState } from "react";
import * as signalR from "@microsoft/signalr";

export function useSensorStream() {
  const sensorHubApiUrl = import.meta.env.VITE_SENSOR_HUB_API_URL;
  const statsApiUrl = import.meta.env.VITE_STATS_API_URL;
  const alertsApiUrl = import.meta.env.VITE_ALERTS_API_URL;
  const [points, setPoints] = useState([]);
  const [stats, setStats] = useState({ count: 0, avg: 0, min: 0, max: 0 });
  const [alerts, setAlerts] = useState([]);

  // Connect to SignalR for live sensor data
  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(sensorHubApiUrl)
      .withAutomaticReconnect()
      .build();

    connection.start().catch((err) => console.error("SignalR Connection Error:", err));

    connection.on("ReceiveSensorDataBatch", (batch) => {
      const newPoints = batch.map((p, idx) => ({
        id: idx,
        value: p.value,
        sensorId: p.sensorId,
        timestamp: new Date(p.timestamp).getTime(),
      }));

      setPoints((prev) => {
        const merged = [...prev, ...newPoints];
        // Keep max 100,000 readings
        if (merged.length > 100000) merged.splice(0, merged.length - 100000);
        return merged;
      });
    });

    return () => {
      connection.stop();
    };
  }, []);

  // Fetch statistics periodically (every 5 seconds)
  useEffect(() => {
    const fetchStats = async () => {
      try {
        const res = await fetch(statsApiUrl);
        const data = await res.json();
        setStats(data);
      } catch (err) {
        console.error("Error fetching statistics:", err);
      }
    };

    fetchStats();
    const interval = setInterval(fetchStats, 5000);
    return () => clearInterval(interval);
  }, []);

  // Fetch alerts periodically (every 3 seconds)
  useEffect(() => {
    const fetchAlerts = async () => {
      try {
        const res = await fetch(alertsApiUrl);
        const data = await res.json();
        setAlerts(
          data.map((a) => ({
            ...a,
            timestamp: new Date(a.timestamp).getTime(),
          }))
        );
      } catch (err) {
        console.error("Error fetching alerts:", err);
      }
    };

    fetchAlerts();
    const interval = setInterval(fetchAlerts, 3000);
    return () => clearInterval(interval);
  }, []);

  return { points, stats, alerts };
}
