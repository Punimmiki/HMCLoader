// Thin typed wrapper over the Magic Box REST API.
// Uses relative /api URLs (proxied to the .NET backend in dev — see vite.config.ts).

export interface TemplateSheetSummary {
  id: string;
  sheetName: string;
  fieldCount: number;
}

export interface TemplateFileSummary {
  id: string;
  module: string;
  code: string;
  name: string;
  fileName: string;
  sheets: TemplateSheetSummary[];
}

export interface TemplateField {
  id: string;
  columnIndex: number;
  systemCode: string;
  labelEn: string;
  labelTh: string;
  required: "Optional" | "Required" | "EitherOr";
  dataType: string;
  rawType: string;
  maxLength: number | null;
  masterLookup: string;
  note: string;
}

async function get<T>(url: string): Promise<T> {
  const res = await fetch(url);
  if (!res.ok) throw new Error(`${res.status} ${res.statusText}`);
  return res.json() as Promise<T>;
}

export const api = {
  listTemplates: (module?: string) =>
    get<TemplateFileSummary[]>(`/api/templates${module ? `?module=${module}` : ""}`),

  getSheet: (sheetId: string) =>
    get<{ id: string; sheetName: string; fields: TemplateField[] }>(
      `/api/templates/sheets/${sheetId}`
    )
};
