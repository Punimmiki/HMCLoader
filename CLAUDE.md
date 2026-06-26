# CLAUDE.md — Magic Box (HmcLoader)

> Read this first. It orients an AI assistant (or a new dev) so the next session can
> continue without re-discovering the domain. Keep it updated as the project evolves.

## What this project is

**Magic Box** is a data-loader tool that maps customers' **OG (Original)** files —
which arrive every period in many different layouts — into the central **Humantrix
Interface Templates** (`IFI-X8...`) that the Humantrix (HMTX) system accepts.

The reference model is **Salesforce Data Loader**: six operations
(Insert / Update / Upsert / Delete / Export / ExportAll), a **column-mapping** step,
and a **saved mapping per customer** that is reused each period. Output today is a file
the user imports manually; **auto-import to HMTX** is a future phase.

**Current focus: the PY (Payroll) module only.**

## Glossary (use these exact terms)

| Term | Meaning |
|------|---------|
| **OG** | Original file the customer sends us (formerly "Sample"). Varies per customer. |
| **Template** | Central Humantrix Interface Template (`IFI-X8...` workbook) we map into. |
| **Entry type / Sheet** | One sheet inside a Template workbook (e.g. "2 OverrideReg.-AllEntrySpecial"). One file has many. |
| **Mapping** | Saved rules linking one customer's OG columns → one Template sheet's fields. |
| **HMTX** | Humantrix, the destination system. |

## Domain facts learned from the REAL files (don't re-derive these)

The template files live in `Interface Template/Interface Template/Template/Import/<MODULE>/`.
OG examples live in `Interface Template/Interface Template/Sample/` (Bonus.xls, OT.xls, ...).
A full parse of all 18 PY templates is saved at **`doc/py-payroll-catalog.json`**.

1. **Template = workbook with MANY entry-type sheets.** e.g. `IFI-X8PY008-EmployeeCompensation`
   has 6 sheets. Model is 3 layers: **TemplateFile → TemplateSheet → TemplateField**.
2. **Header is a 4-5 row band**, detected by `#H` in the first cell of each header row:
   - row 1: field code + required marker, e.g. `* (PY48_Amount)`
   - row 2: English label
   - row 3: Thai label
   - row 4: data type + length, e.g. `String 15`, `Numeric`, `String DD/MM/YYYY`, `String YYYY/MM/S`
   - row 5: notes — master lookup `[M: Currency]`, special values `D = Delete`, either-or rules
   - **Data begins on the row after the last header row.**
3. **Required markers:** `*` = required, `*/O` = either-or (conditional), none = optional.
4. **Master-data lookups** appear as `[M: Currency]`, `[M: Business Unit]`, `[M: Compensation Master]`.
5. **Mapping needs more than column→column.** Real OG files set fixed values per load
   (`CompensationCode=BONUS`, `Currency=THB`, period) and need transforms (date/period
   reformat, sums). Hence `FieldMapping.SourceKind` = Column | Constant | Expression.
6. Today the OG file already embeds a copy of the target sheet and someone copies data in
   by hand — **that manual step is exactly what Magic Box replaces.**

## Architecture (Clean Architecture, .NET 8 + React)

```
src/
  MagicBox.Domain          entities + enums (NO framework deps)
  MagicBox.Application      interfaces (abstractions) + DTOs; depends on Domain only
  MagicBox.Infrastructure   NPOI parser, EF Core DbContext; implements Application
  MagicBox.Api              ASP.NET Core Web API (controllers, DI, Swagger)
client/                     React + TypeScript (Vite)
tests/
  MagicBox.Infrastructure.Tests   xUnit; parser test runs on the real PY file
doc/                        design + architecture docs, parsed catalog
```

Dependency rule: **Domain ← Application ← Infrastructure ← Api**. Never reference outward.

The **Core Engine** lives in Infrastructure (impl) behind Application interfaces:
`ITemplateParser`, `IOgReader`, `IMappingResolver`, `IValidationEngine`,
`ITransformEngine`, `IOutputGenerator`, `IJobRunner`. Keep them framework-free and tested.

## Build / run (prerequisites NOT yet installed on this machine)

Install first: **.NET 8 SDK**, **Node.js 20+**. (SQL Server LocalDB or change the
connection string in `src/MagicBox.Api/appsettings.json`.)

```powershell
# backend
dotnet restore
dotnet build
dotnet test                                   # runs the parser test against real PY files
dotnet run --project src/MagicBox.Api         # API + Swagger

# frontend
cd client
npm install
npm run dev                                   # http://localhost:5173 (proxies /api)
```

EF Core migrations (after install):
```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add Initial --project src/MagicBox.Infrastructure --startup-project src/MagicBox.Api
dotnet ef database update     --project src/MagicBox.Infrastructure --startup-project src/MagicBox.Api
```

## Status & roadmap

- **Phase 1 (in progress): Template Catalog.** Parser is ported from the proven prototype
  (`NpoiTemplateParser`) and `TemplatesController` imports/lists. **Next:** add EF migration,
  a seeding command to import all PY templates, finish the catalog browse UI.
- **Phase 2: Mapping + Engine.** Implement `MappingResolver`, `ValidationEngine`,
  `TransformEngine`; build the Mapping Studio UI; Save mapping per customer.
- **Phase 3: Run + Output.** `JobRunner` + `OutputGenerator` + Results view → manual import works.
- **Phase 4: Expand modules + auto-import to HMTX.**

## Conventions

- Enums stored as **strings** in the DB (see `MagicBoxDbContext.OnModelCreating`).
- A bad OG row must **never** abort the whole job — record a `JobResultRow` and continue.
- `Update`/`Upsert`/`Delete` require `LoadJob.MatchField`; validate before running.
- Don't commit customer data — `storage/` and uploaded files are git-ignored.

## Key references

- `doc/magic-box-design.html` — data model + operations spec (visual)
- `doc/magic-box-architecture.html` — layered architecture + runtime flow (visual)
- `doc/py-payroll-catalog.json` — parsed field catalog for all 18 PY templates
