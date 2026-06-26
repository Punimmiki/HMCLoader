import { useEffect, useState } from "react";
import { api, type TemplateFileSummary } from "./api/client";

// Phase 1 placeholder screen: lists imported PY templates from the catalog.
// Phase 2 replaces this with the Mapping Studio (Upload OG -> map -> save).
export default function App() {
  const [templates, setTemplates] = useState<TemplateFileSummary[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api
      .listTemplates("PY")
      .then(setTemplates)
      .catch((e) => setError(String(e)))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div className="page">
      <header className="topbar">
        <span className="logo">📦 Magic Box</span>
        <span className="sub">Data Loader · PY-Payroll</span>
      </header>

      <main className="content">
        <h1>Template Catalog</h1>
        <p className="muted">
          รายการ Interface Template ที่นำเข้าระบบแล้ว (โมดูล Payroll)
        </p>

        {loading && <p>กำลังโหลด…</p>}
        {error && <p className="error">โหลดไม่สำเร็จ: {error}</p>}

        {!loading && !error && templates.length === 0 && (
          <p className="muted">
            ยังไม่มี template — เรียก <code>POST /api/templates/import</code> เพื่อนำเข้า
          </p>
        )}

        <div className="grid">
          {templates.map((t) => (
            <article key={t.id} className="card">
              <div className="code">{t.code}</div>
              <div className="name">{t.name}</div>
              <ul className="sheets">
                {t.sheets.map((s) => (
                  <li key={s.id}>
                    {s.sheetName} <span className="count">{s.fieldCount} fields</span>
                  </li>
                ))}
              </ul>
            </article>
          ))}
        </div>
      </main>
    </div>
  );
}
