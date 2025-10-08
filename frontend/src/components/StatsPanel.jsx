export default function StatsPanel({ stats }) {
  return (
    <div
      style={{
        background: "#1e293b",
        padding: "1rem",
        borderRadius: "10px",
        color: "#fff",
        fontFamily: "Arial, sans-serif",
      }}
    >
      <h3 style={{ marginBottom: "0.5rem" }}>Live Stats</h3>
      <p>Count: {stats.count}</p>
      <p>Average: {stats.avg}</p>
      <p>Min: {stats.min}</p>
      <p>Max: {stats.max}</p>
    </div>
  );
}
