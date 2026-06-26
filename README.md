# Magic Box — Data Loader (HmcLoader)

Maps customer **OG (Original)** files into **Humantrix Interface Templates** (`IFI-X8...`),
so the monthly data-prep work is set up once per customer and reused — modeled on
**Salesforce Data Loader** (Insert / Update / Upsert / Delete / Export / ExportAll).

**Current focus: PY (Payroll).**

## Stack

- **Backend:** .NET 8, ASP.NET Core Web API, EF Core (SQL Server), NPOI (reads legacy `.xls`)
- **Frontend:** React + TypeScript (Vite)
- **Architecture:** Clean Architecture — `Domain ← Application ← Infrastructure ← Api`

## Layout

```
src/        Domain · Application · Infrastructure · Api
client/     React + TypeScript app
tests/      xUnit (parser tests run against the real PY template files)
doc/        design & architecture docs + parsed field catalog
Interface Template/   source IFI templates + OG samples (input data)
```

## Quick start

> Requires the **.NET 8 SDK** and **Node.js 20+** (not yet installed on the dev machine).

```powershell
dotnet build
dotnet test
dotnet run --project src/MagicBox.Api      # Swagger at the printed https URL

cd client && npm install && npm run dev    # http://localhost:5173
```

## Where to start reading

1. **[CLAUDE.md](CLAUDE.md)** — domain facts, glossary, conventions, roadmap (read this first).
2. **[doc/DEVELOPMENT.md](doc/DEVELOPMENT.md)** — how to extend each layer, with examples.
3. **[doc/magic-box-architecture.html](doc/magic-box-architecture.html)** — visual architecture.

## Status

Phase 1 (Template Catalog) in progress. See the roadmap in [CLAUDE.md](CLAUDE.md).
