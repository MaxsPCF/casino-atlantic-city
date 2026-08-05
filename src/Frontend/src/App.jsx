import { useState, useEffect, useCallback } from "react";

// ─── API Client ───────────────────────────────────────────
const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5000";

const api = {
  async post(path, body, token) {
    const res = await fetch(`${API_URL}/api${path}`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
      },
      body: JSON.stringify(body),
    });
    if (!res.ok) throw await res.json();
    return res.json();
  },
  async get(path, token) {
    const res = await fetch(`${API_URL}/api${path}`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    if (!res.ok) throw await res.json();
    return res.json();
  },
  async upload(path, formData, token) {
    const res = await fetch(`${API_URL}/api${path}`, {
      method: "POST",
      headers: { Authorization: `Bearer ${token}` },
      body: formData,
    });
    if (!res.ok) throw await res.json();
    return res.json();
  },
};

// ─── Status Badge ─────────────────────────────────────────
const STATUS_STYLES = {
  Pendiente:   { bg: "#2d2d1a", color: "#f0c040", border: "#f0c040" },
  "En proceso":{ bg: "#1a2d3d", color: "#40b0f0", border: "#40b0f0" },
  Cargado:     { bg: "#1a2d1a", color: "#40d080", border: "#40d080" },
  Finalizado:  { bg: "#1a1a3d", color: "#8080f0", border: "#8080f0" },
  Notificado:  { bg: "#1a2d1a", color: "#40f0a0", border: "#40f0a0" },
  Rechazado:   { bg: "#3d1a1a", color: "#f04040", border: "#f04040" },
  Bloqueado:   { bg: "#2d1a2d", color: "#d080d0", border: "#d080d0" },
};

function StatusBadge({ status }) {
  const s = STATUS_STYLES[status] || { bg: "#222", color: "#888", border: "#555" };
  return (
    <span style={{
      background: s.bg, color: s.color,
      border: `1px solid ${s.border}`,
      padding: "3px 10px", borderRadius: 20, fontSize: 12, fontWeight: 700,
      letterSpacing: "0.05em", textTransform: "uppercase"
    }}>{status}</span>
  );
}

// ─── Login Screen ─────────────────────────────────────────
function LoginScreen({ onLogin }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    setLoading(true); setError("");
    try {
      const data = await api.post("/auth/login", { email, password });
      onLogin(data);
    } catch (err) {
      setError(err.message || "Credenciales inválidas");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div style={{
      minHeight: "100vh", background: "#0a0a12",
      display: "flex", alignItems: "center", justifyContent: "center",
      fontFamily: "'DM Sans', sans-serif"
    }}>
      {/* Background pattern */}
      <div style={{
        position: "fixed", inset: 0,
        backgroundImage: `radial-gradient(circle at 20% 50%, rgba(240,192,64,0.08) 0%, transparent 50%),
                          radial-gradient(circle at 80% 20%, rgba(64,176,240,0.05) 0%, transparent 40%)`,
        pointerEvents: "none"
      }} />

      <div style={{
        width: 400, background: "#12121e",
        border: "1px solid rgba(240,192,64,0.2)",
        borderRadius: 16, padding: "48px 40px",
        boxShadow: "0 32px 64px rgba(0,0,0,0.6), inset 0 1px 0 rgba(255,255,255,0.05)",
        position: "relative", zIndex: 1
      }}>
        {/* Logo */}
        <div style={{ textAlign: "center", marginBottom: 40 }}>
          <div style={{ fontSize: 40, marginBottom: 8 }}>|7|7|7|</div>
          <h1 style={{ color: "#f0c040", margin: 0, fontSize: 24, fontWeight: 800, letterSpacing: "-0.02em" }}>
            ATLANTIC CITY
          </h1>
          <p style={{ color: "#555", margin: "4px 0 0", fontSize: 13, letterSpacing: "0.12em" }}>
            CASINO & SPORTS
          </p>
        </div>

        <form onSubmit={handleSubmit}>
          <div style={{ marginBottom: 20 }}>
            <label style={{ display: "block", color: "#888", fontSize: 12, fontWeight: 600, letterSpacing: "0.08em", marginBottom: 8, textTransform: "uppercase" }}>
              Correo electrónico
            </label>
            <input
              type="email" value={email} onChange={e => setEmail(e.target.value)}
              required placeholder="usuario@casino.com"
              style={{
                width: "100%", padding: "12px 16px", background: "#1a1a2e",
                border: "1px solid rgba(255,255,255,0.1)", borderRadius: 8,
                color: "#fff", fontSize: 14, outline: "none", boxSizing: "border-box",
                transition: "border-color 0.2s"
              }}
              onFocus={e => e.target.style.borderColor = "#f0c040"}
              onBlur={e => e.target.style.borderColor = "rgba(255,255,255,0.1)"}
            />
          </div>

          <div style={{ marginBottom: 24 }}>
            <label style={{ display: "block", color: "#888", fontSize: 12, fontWeight: 600, letterSpacing: "0.08em", marginBottom: 8, textTransform: "uppercase" }}>
              Contraseña
            </label>
            <input
              type="password" value={password} onChange={e => setPassword(e.target.value)}
              required placeholder="••••••••"
              style={{
                width: "100%", padding: "12px 16px", background: "#1a1a2e",
                border: "1px solid rgba(255,255,255,0.1)", borderRadius: 8,
                color: "#fff", fontSize: 14, outline: "none", boxSizing: "border-box",
              }}
              onFocus={e => e.target.style.borderColor = "#f0c040"}
              onBlur={e => e.target.style.borderColor = "rgba(255,255,255,0.1)"}
            />
          </div>

          {error && (
            <div style={{
              background: "rgba(240,64,64,0.1)", border: "1px solid rgba(240,64,64,0.3)",
              borderRadius: 8, padding: "10px 14px", color: "#f04040", fontSize: 13, marginBottom: 16
            }}>{error}</div>
          )}

          <button type="submit" disabled={loading} style={{
            width: "100%", padding: "14px", background: loading ? "#555" : "#f0c040",
            color: "#0a0a12", border: "none", borderRadius: 8, fontSize: 15,
            fontWeight: 800, cursor: loading ? "not-allowed" : "pointer",
            letterSpacing: "0.05em", transition: "all 0.2s",
            fontFamily: "'DM Sans', sans-serif"
          }}>
            {loading ? "Verificando..." : "INGRESAR"}
          </button>
        </form>

        <p style={{ color: "#333", textAlign: "center", fontSize: 12, marginTop: 24 }}>
          maxs.admin@casino.com - Admin@2026
        </p>
      </div>
    </div>
  );
}

// ─── Upload Screen ────────────────────────────────────────
function UploadScreen({ token }) {
  const [file, setFile] = useState(null);
  const [periodo, setPeriodo] = useState("");
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);
  const [drag, setDrag] = useState(false);

  async function handleUpload() {
    if (!file || !periodo) return;
    setLoading(true); setResult(null);
    try {
      const form = new FormData();
      form.append("file", file);
      form.append("periodo", periodo);
      const data = await api.upload("/upload", form, token);
      setResult({ ok: true, data });
    } catch (err) {
      setResult({ ok: false, message: err.message || "Error al subir" });
    } finally {
      setLoading(false);
    }
  }

  return (
    <div>
      <h2 style={{ color: "#f0c040", margin: "0 0 24px", fontSize: 22, fontWeight: 800 }}>
        Carga Masiva de Datos
      </h2>

      {/* Drop zone */}
      <div
        onDragOver={e => { e.preventDefault(); setDrag(true); }}
        onDragLeave={() => setDrag(false)}
        onDrop={e => { e.preventDefault(); setDrag(false); const f = e.dataTransfer.files[0]; if (f) setFile(f); }}
        onClick={() => document.getElementById("file-input").click()}
        style={{
          border: `2px dashed ${drag ? "#f0c040" : file ? "#40d080" : "rgba(255,255,255,0.15)"}`,
          borderRadius: 12, padding: "40px 24px", textAlign: "center",
          cursor: "pointer", transition: "all 0.2s",
          background: drag ? "rgba(240,192,64,0.05)" : "rgba(255,255,255,0.02)",
          marginBottom: 24
        }}
      >
        <input id="file-input" type="file" accept=".xlsx,.xls" style={{ display: "none" }}
          onChange={e => setFile(e.target.files[0])} />
        <div style={{ fontSize: 36, marginBottom: 12 }}>{file ? "📊" : "📁"}</div>
        {file ? (
          <>
            <p style={{ color: "#40d080", fontWeight: 700, margin: "0 0 4px" }}>{file.name}</p>
            <p style={{ color: "#555", fontSize: 13, margin: 0 }}>
              {(file.size / 1024).toFixed(1)} KB — Click para cambiar
            </p>
          </>
        ) : (
          <>
            <p style={{ color: "#888", margin: "0 0 4px", fontWeight: 600 }}>
              Arrastra tu archivo Excel aquí
            </p>
            <p style={{ color: "#444", fontSize: 13, margin: 0 }}>.xlsx · .xls · Máximo 50MB</p>
          </>
        )}
      </div>

      {/* Periodo */}
      <div style={{ marginBottom: 24 }}>
        <label style={{ display: "block", color: "#888", fontSize: 12, fontWeight: 600, letterSpacing: "0.08em", marginBottom: 8, textTransform: "uppercase" }}>
          Período (ej: 2026-01)
        </label>
        <input
          type="text" value={periodo} onChange={e => setPeriodo(e.target.value)}
          placeholder="2026-01"
          style={{
            width: "100%", maxWidth: 300, padding: "12px 16px", background: "#1a1a2e",
            border: "1px solid rgba(255,255,255,0.1)", borderRadius: 8,
            color: "#fff", fontSize: 14, outline: "none", boxSizing: "border-box"
          }}
        />
      </div>

      <button
        onClick={handleUpload}
        disabled={!file || !periodo || loading}
        style={{
          padding: "14px 32px", background: (!file || !periodo || loading) ? "#2a2a3e" : "#f0c040",
          color: (!file || !periodo || loading) ? "#555" : "#0a0a12",
          border: "none", borderRadius: 8, fontSize: 15, fontWeight: 800,
          cursor: (!file || !periodo || loading) ? "not-allowed" : "pointer",
          fontFamily: "'DM Sans', sans-serif", letterSpacing: "0.05em"
        }}
      >
        {loading ? "Enviando..." : "INICIAR CARGA"}
      </button>

      {result && (
        <div style={{
          marginTop: 24, padding: "20px 24px", borderRadius: 12,
          background: result.ok ? "rgba(64,208,128,0.08)" : "rgba(240,64,64,0.08)",
          border: `1px solid ${result.ok ? "rgba(64,208,128,0.3)" : "rgba(240,64,64,0.3)"}`,
        }}>
          {result.ok ? (
            <>
              <p style={{ color: "#40d080", fontWeight: 700, margin: "0 0 8px" }}>
                Archivo enviado exitosamente
              </p>
              <p style={{ color: "#888", margin: "0 0 4px", fontSize: 14 }}>
                ID de carga: <strong style={{ color: "#fff" }}>#{result.data.idCarga}</strong>
              </p>
              <p style={{ color: "#888", margin: 0, fontSize: 14 }}>{result.data.mensaje}</p>
            </>
          ) : (
            <p style={{ color: "#f04040", margin: 0, fontWeight: 600 }}>
              {result.message}
            </p>
          )}
        </div>
      )}
    </div>
  );
}

// ─── History Screen ───────────────────────────────────────
function HistorialScreen({ token, onSelectCarga }) {
  const [cargas, setCargas] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchCargas = useCallback(async () => {
    try {
      const data = await api.get("/upload/historial", token);
      setCargas(data);
    } catch { /* handle */ }
    finally { setLoading(false); }
  }, [token]);

  useEffect(() => {
    fetchCargas();
    const interval = setInterval(fetchCargas, 5000); // polling cada 5s
    return () => clearInterval(interval);
  }, [fetchCargas]);

  return (
    <div>
      <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", marginBottom: 24 }}>
        <h2 style={{ color: "#f0c040", margin: 0, fontSize: 22, fontWeight: 800 }}>
          Historial de Cargas
        </h2>
        <button onClick={fetchCargas} style={{
          background: "rgba(255,255,255,0.05)", border: "1px solid rgba(255,255,255,0.1)",
          color: "#888", padding: "8px 16px", borderRadius: 8, cursor: "pointer", fontSize: 13,
          fontFamily: "'DM Sans', sans-serif"
        }}>Actualizar</button>
      </div>

      {loading ? (
        <div style={{ color: "#555", textAlign: "center", padding: 40 }}>Cargando...</div>
      ) : cargas.length === 0 ? (
        <div style={{
          textAlign: "center", padding: "60px 20px",
          border: "1px dashed rgba(255,255,255,0.08)", borderRadius: 12
        }}>
          <div style={{ fontSize: 48, marginBottom: 16 }}>📭</div>
          <p style={{ color: "#444" }}>No hay cargas registradas</p>
        </div>
      ) : (
        <div style={{ overflowX: "auto" }}>
          <table style={{ width: "100%", borderCollapse: "collapse" }}>
            <thead>
              <tr style={{ borderBottom: "1px solid rgba(255,255,255,0.08)" }}>
                {["#", "Archivo", "Período", "Estado", "Total", "OK", "Fallidos", "Fecha", ""].map(h => (
                  <th key={h} style={{
                    padding: "10px 12px", textAlign: "left",
                    color: "#555", fontSize: 11, fontWeight: 700,
                    letterSpacing: "0.1em", textTransform: "uppercase"
                  }}>{h}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {cargas.map(c => (
                <tr key={c.id} style={{
                  borderBottom: "1px solid rgba(255,255,255,0.04)",
                  transition: "background 0.15s"
                }}
                  onMouseEnter={e => e.currentTarget.style.background = "rgba(255,255,255,0.03)"}
                  onMouseLeave={e => e.currentTarget.style.background = "transparent"}
                >
                  <td style={{ padding: "12px", color: "#555", fontSize: 13 }}>#{c.id}</td>
                  <td style={{ padding: "12px", color: "#ccc", fontSize: 13, maxWidth: 180, overflow: "hidden", textOverflow: "ellipsis", whiteSpace: "nowrap" }}>
                    {c.nombreArchivo}
                  </td>
                  <td style={{ padding: "12px", color: "#888", fontSize: 13 }}>{c.periodo}</td>
                  <td style={{ padding: "12px" }}><StatusBadge status={c.estado} /></td>
                  <td style={{ padding: "12px", color: "#888", fontSize: 13, textAlign: "right" }}>{c.totalRegistros ?? "—"}</td>
                  <td style={{ padding: "12px", color: "#40d080", fontSize: 13, textAlign: "right" }}>{c.registrosOk ?? "—"}</td>
                  <td style={{ padding: "12px", color: c.registrosFallidos ? "#f04040" : "#555", fontSize: 13, textAlign: "right" }}>{c.registrosFallidos ?? "—"}</td>
                  <td style={{ padding: "12px", color: "#555", fontSize: 12 }}>
                    {new Date(c.fechaRegistro).toLocaleDateString("es-PE")}
                  </td>
                  <td style={{ padding: "12px" }}>
                    <button onClick={() => onSelectCarga(c.id)} style={{
                      background: "rgba(240,192,64,0.1)", border: "1px solid rgba(240,192,64,0.2)",
                      color: "#f0c040", padding: "5px 12px", borderRadius: 6, cursor: "pointer",
                      fontSize: 12, fontFamily: "'DM Sans', sans-serif"
                    }}>Ver</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

// ─── Detail Screen ────────────────────────────────────────
function DetalleScreen({ token, cargaId, onBack }) {
  const [carga, setCarga] = useState(null);
  const [datos, setDatos] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function load() {
      try {
        const [c, d] = await Promise.all([
          api.get(`/upload/${cargaId}`, token),
          api.get(`/upload/${cargaId}/datos`, token)
        ]);
        setCarga(c); setDatos(d?.items || d || []);
      } catch { /* handle */ }
      finally { setLoading(false); }
    }
    load();
    const i = setInterval(load, 5000);
    return () => clearInterval(i);
  }, [cargaId, token]);

  if (loading) return <div style={{ color: "#555", padding: 40 }}>Cargando...</div>;

  return (
    <div>
      <button onClick={onBack} style={{
        background: "none", border: "none", color: "#f0c040", cursor: "pointer",
        fontSize: 14, padding: "0 0 20px", fontFamily: "'DM Sans', sans-serif",
        display: "flex", alignItems: "center", gap: 6
      }}> 🔙 Volver al historial</button>

      {carga && (
        <div style={{ marginBottom: 32 }}>
          <div style={{ display: "flex", alignItems: "center", gap: 16, marginBottom: 20 }}>
            <h2 style={{ color: "#f0c040", margin: 0, fontSize: 20, fontWeight: 800 }}>
              Carga #{carga.id}
            </h2>
            <StatusBadge status={carga.estado} />
          </div>

          <div style={{
            display: "grid", gridTemplateColumns: "repeat(auto-fit, minmax(160px, 1fr))",
            gap: 16, marginBottom: 24
          }}>
            {[
              { label: "Archivo", value: carga.nombreArchivo },
              { label: "Período", value: carga.periodo },
              { label: "Total registros", value: carga.totalRegistros ?? "—" },
              { label: "Registros OK", value: carga.registrosOk ?? "—", color: "#40d080" },
              { label: "Fallidos", value: carga.registrosFallidos ?? "—", color: carga.registrosFallidos ? "#f04040" : "#555" },
              { label: "Fecha inicio", value: carga.fechaRegistro ? new Date(carga.fechaRegistro).toLocaleString("es-PE") : "—" },
            ].map(item => (
              <div key={item.label} style={{
                background: "rgba(255,255,255,0.03)",
                border: "1px solid rgba(255,255,255,0.07)",
                borderRadius: 10, padding: "16px 20px"
              }}>
                <p style={{ color: "#555", fontSize: 11, fontWeight: 700, letterSpacing: "0.1em", textTransform: "uppercase", margin: "0 0 6px" }}>
                  {item.label}
                </p>
                <p style={{ color: item.color || "#ccc", fontSize: 16, fontWeight: 700, margin: 0, overflow: "hidden", textOverflow: "ellipsis", whiteSpace: "nowrap" }}>
                  {item.value}
                </p>
              </div>
            ))}
          </div>
        </div>
      )}

      <h3 style={{ color: "#888", fontSize: 14, fontWeight: 700, letterSpacing: "0.08em", textTransform: "uppercase", marginBottom: 16 }}>
        Registros procesados
      </h3>
      {datos.length === 0 ? (
        <p style={{ color: "#444" }}>No hay registros procesados aún.</p>
      ) : (
        <div style={{ overflowX: "auto" }}>
          <table style={{ width: "100%", borderCollapse: "collapse", fontSize: 13 }}>
            <thead>
              <tr style={{ borderBottom: "1px solid rgba(255,255,255,0.08)" }}>
                {["Código", "Nombre", "Categoría", "Precio", "Cantidad", "Período"].map(h => (
                  <th key={h} style={{ padding: "8px 12px", textAlign: "left", color: "#555", fontSize: 11, fontWeight: 700, letterSpacing: "0.1em", textTransform: "uppercase" }}>{h}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {datos.map((d, i) => (
                <tr key={i} style={{ borderBottom: "1px solid rgba(255,255,255,0.03)" }}>
                  <td style={{ padding: "10px 12px", color: "#f0c040", fontFamily: "monospace" }}>{d.codigoProducto}</td>
                  <td style={{ padding: "10px 12px", color: "#ccc" }}>{d.nombreProducto}</td>
                  <td style={{ padding: "10px 12px", color: "#888" }}>{d.categoria}</td>
                  <td style={{ padding: "10px 12px", color: "#40d080" }}>${Number(d.precio).toFixed(2)}</td>
                  <td style={{ padding: "10px 12px", color: "#888" }}>{d.cantidad}</td>
                  <td style={{ padding: "10px 12px", color: "#555" }}>{d.periodo}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

// ─── Main App ─────────────────────────────────────────────
export default function App() {
  const [auth, setAuth] = useState(() => {
    const saved = sessionStorage.getItem("casino_auth");
    return saved ? JSON.parse(saved) : null;
  });
  const [activeTab, setActiveTab] = useState("upload");
  const [selectedCarga, setSelectedCarga] = useState(null);

  function handleLogin(data) {
    sessionStorage.setItem("casino_auth", JSON.stringify(data));
    setAuth(data);
  }

  function handleLogout() {
    sessionStorage.removeItem("casino_auth");
    setAuth(null);
  }

  if (!auth) return <LoginScreen onLogin={handleLogin} />;

  const NAV_ITEMS = [
    { id: "upload", icon: "-", label: "Nueva Carga" },
    { id: "historial", icon: "-", label: "Historial" },
  ];

  return (
    <div style={{ minHeight: "100vh", background: "#0a0a12", fontFamily: "'DM Sans', sans-serif", color: "#e0e0e0" }}>
      {/* Sidebar */}
      <div style={{
        position: "fixed", left: 0, top: 0, bottom: 0, width: 240,
        background: "#0e0e1a", borderRight: "1px solid rgba(255,255,255,0.06)",
        display: "flex", flexDirection: "column"
      }}>
        {/* Brand */}
        <div style={{ padding: "28px 24px 24px", borderBottom: "1px solid rgba(255,255,255,0.06)" }}>
          <div style={{ fontSize: 28, marginBottom: 4 }}>|=|</div>
          <div style={{ color: "#f0c040", fontSize: 15, fontWeight: 800, letterSpacing: "0.05em" }}>ATLANTIC CITY</div>
          <div style={{ color: "#555", fontSize: 11, letterSpacing: "0.15em" }}>CASINO & SPORTS</div>
        </div>

        {/* Nav */}
        <nav style={{ flex: 1, padding: "16px 12px" }}>
          {NAV_ITEMS.map(item => (
            <button key={item.id} onClick={() => { setActiveTab(item.id); setSelectedCarga(null); }}
              style={{
                width: "100%", padding: "12px 14px", borderRadius: 8, border: "none",
                cursor: "pointer", display: "flex", alignItems: "center", gap: 12,
                background: activeTab === item.id ? "rgba(240,192,64,0.1)" : "transparent",
                color: activeTab === item.id ? "#f0c040" : "#666",
                fontFamily: "'DM Sans', sans-serif", fontSize: 14, fontWeight: 600,
                textAlign: "left", marginBottom: 4, transition: "all 0.15s",
                borderLeft: activeTab === item.id ? "2px solid #f0c040" : "2px solid transparent"
              }}>
              {item.icon} {item.label}
            </button>
          ))}
        </nav>

        {/* User */}
        <div style={{ padding: "16px 20px", borderTop: "1px solid rgba(255,255,255,0.06)" }}>
          <p style={{ color: "#888", fontSize: 12, margin: "0 0 4px", overflow: "hidden", textOverflow: "ellipsis", whiteSpace: "nowrap" }}>
            {auth.email}
          </p>
          <p style={{ color: "#f0c040", fontSize: 11, fontWeight: 700, letterSpacing: "0.1em", textTransform: "uppercase", margin: "0 0 12px" }}>
            {auth.rol}
          </p>
          <button onClick={handleLogout} style={{
            background: "rgba(240,64,64,0.1)", border: "1px solid rgba(240,64,64,0.2)",
            color: "#f04040", padding: "7px 14px", borderRadius: 6,
            cursor: "pointer", fontSize: 12, fontFamily: "'DM Sans', sans-serif", width: "100%"
          }}>Cerrar sesión</button>
        </div>
      </div>

      {/* Main content */}
      <main style={{ marginLeft: 240, padding: "40px 48px", maxWidth: 1100 }}>
        {activeTab === "upload" && <UploadScreen token={auth.accessToken} />}
        {activeTab === "historial" && !selectedCarga && (
          <HistorialScreen token={auth.accessToken} onSelectCarga={id => { setSelectedCarga(id); }} />
        )}
        {activeTab === "historial" && selectedCarga && (
          <DetalleScreen token={auth.accessToken} cargaId={selectedCarga} onBack={() => setSelectedCarga(null)} />
        )}
      </main>
    </div>
  );
}
