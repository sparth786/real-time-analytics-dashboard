import { useEffect, useState } from "react";

export default function AlertPanel({ alerts }) {
  const [recentAlert, setRecentAlert] = useState(null);
  const [blink, setBlink] = useState(false);

  useEffect(() => {
    if (alerts && alerts.length > 0) {
      const latest = alerts[alerts.length - 1];
      setRecentAlert(latest);
      setBlink(true);
      const timeout = setTimeout(() => setBlink(false), 800);
      return () => clearTimeout(timeout);
    }
  }, [alerts]);

  return (
    <div
      style={{
        background: "#1e293b",
        padding: "1rem",
        borderRadius: "10px",
        color: "#fff",
        fontFamily: "Arial, sans-serif",
        boxShadow: blink
          ? "0 0 20px 4px rgba(255, 0, 0, 0.5)"
          : "0 0 10px rgba(0,0,0,0.3)",
        transition: "box-shadow 0.3s ease",
        position: "relative",
        maxHeight: "250px",
        overflowY: "auto",
      }}
    >
      <h3>⚠️ Alerts</h3>

      {alerts.length === 0 ? (
        <p style={{ color: "#aaa" }}>No anomalies detected.</p>
      ) : (
        <ul style={{ listStyle: "none", padding: 0, marginTop: "10px" }}>
          {alerts.map((a, idx) => (
            <li key={idx} style={{ marginBottom: "6px" }}>
              <strong>{new Date(a.timestamp).toLocaleTimeString()}:</strong>{" "}
              {a.message}
            </li>
          ))}
        </ul>
      )}

      {/* Toast popup */}
      {recentAlert && (
        <div
          style={{
            position: "absolute",
            top: "-60px",
            right: "10px",
            background: "#dc2626",
            color: "white",
            padding: "10px 16px",
            borderRadius: "8px",
            boxShadow: "0 4px 10px rgba(0,0,0,0.3)",
            animation: "fadeInOut 3s ease-in-out",
          }}
        >
          🚨 {recentAlert.message}
        </div>
      )}

      <style>
        {`
          @keyframes fadeInOut {
            0% { opacity: 0; transform: translateY(-10px); }
            10% { opacity: 1; transform: translateY(0); }
            80% { opacity: 1; transform: translateY(0); }
            100% { opacity: 0; transform: translateY(-10px); }
          }
        `}
      </style>
    </div>
  );
}
