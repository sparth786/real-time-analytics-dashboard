import { useSensorStream } from "./api/useSensorStream";
import LiveChart from "./components/LiveChart";
import StatsPanel from "./components/StatsPanel";
import AlertPanel from "./components/AlertPanel";

export default function App() {
  const { points, stats, alerts } = useSensorStream();

  return (
    <div style={{ backgroundColor: "#0f172a", color: "white", height: "100vh", padding: "20px", fontFamily: "Arial, sans-serif" }}>
      <h2>🚀 Real-Time Analytics Dashboard</h2>

      <div style={{ display: "grid", gridTemplateColumns: "2fr 1fr", gap: "20px" }}>
        <div style={{ background: "#1e293b", padding: "15px", borderRadius: "10px" }}>
          <LiveChart points={points} />
        </div>

        <div style={{ display: "flex", flexDirection: "column", gap: "20px" }}>
          <StatsPanel stats={stats} />
          <AlertPanel alerts={alerts} />
        </div>
      </div>
    </div>
  );
}
