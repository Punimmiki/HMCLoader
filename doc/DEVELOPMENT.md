# Development Guide — Magic Box

This explains **how to extend each layer**. Pair it with [../CLAUDE.md](../CLAUDE.md)
(domain facts + roadmap). Examples use the PY-Payroll module.

## Mental model

An OG row flows through the Core Engine like this:

```
OG row ──▶ MappingResolver ──▶ resolved values ──▶ ValidationEngine ──▶ TransformEngine ──▶ output row
            (column/constant/    (SystemCode→raw)    (required, */O,       (DD/MM/YYYY,
             expression)                              datatype, master)     YYYY/MM/S, numeric)
```

`JobRunner` drives this per row, writes a `JobResultRow` for each, and never aborts the
whole job because one row failed. `OutputGenerator` reproduces the template's header band
and appends the transformed rows.

## Project responsibilities

| Project | Put here | Never put here |
|---------|----------|----------------|
| `MagicBox.Domain` | entities, enums, pure rules | EF Core, NPOI, ASP.NET, I/O |
| `MagicBox.Application` | interfaces (`I*`), DTOs/models | concrete impls, framework code |
| `MagicBox.Infrastructure` | NPOI parsers, EF Core, engine impls | HTTP/controllers |
| `MagicBox.Api` | controllers, DI wiring, Swagger | business logic |

## The parser (already done — your template for porting)

`Infrastructure/Parsing/NpoiTemplateParser.cs` is a faithful port of the PowerShell
prototype that produced `py-payroll-catalog.json`. It:

- opens `.xls`/`.xlsx` via `WorkbookFactory` (NPOI handles legacy `.xls`),
- finds header rows by `#H` in the first cell,
- maps header rows by position → code/EN/TH/type/note,
- parses required marker (`*`, `*/O`), system code `(...)`, master lookup `[M: ...]`,
  data type, and `String N` max length.

Its safety net is `tests/MagicBox.Infrastructure.Tests/NpoiTemplateParserTests.cs`, which
runs on the real `IFI-X8PY008` file. **Run `dotnet test` after touching the parser.**

## Phase 2 — implementing the engine (next up)

Create these in `Infrastructure/Engine/` and register them in
`Infrastructure/DependencyInjection.cs`:

### `MappingResolver : IMappingResolver`
For each `FieldMapping`, produce the raw value:
- `Column` → `ogRow[mapping.SourceColumn]`
- `Constant` → `mapping.ConstantValue`
- `Expression` → evaluate (start simple: date/period reformat, concat, fixed lookups)
- fall back to `DefaultValue` when the result is empty.
Return a dict keyed by the target field's `SystemCode`.

### `ValidationEngine : IValidationEngine`
Walk the sheet's `TemplateField`s:
- `Required` → value must be non-empty.
- `EitherOr` (`*/O`) → at least one field in the either-or group present.
  (Group membership comes from the row-5 note text, e.g. "Require either period from or
  effective date from" — parse/define groups when you implement this.)
- data type / `MaxLength` checks.
- `MasterLookup` non-empty → value must exist in the reference data set.
Accumulate into `ValidationResult` (don't throw).

### `TransformEngine : ITransformEngine`
Convert raw → template format by `field.DataType`:
- `Date` → `DD/MM/YYYY`
- `Period` → `YYYY/MM/S`
- `Numeric` → invariant numeric string
- else passthrough/trim to `MaxLength`.

### `OutputGenerator : IOutputGenerator`
With NPOI, copy the template sheet's header band (rows `1..DataStartRow-1`), then write
each output row starting at `DataStartRow`, placing values by `TemplateField.ColumnIndex`.

### `JobRunner : IJobRunner`
Read OG (`IOgReader`) → for each row: resolve → validate → (if valid) transform & collect;
record `JobResultRow`; update `LoadJob` counts and status; call `OutputGenerator`; set
`OutputFilePath`. Guard: `Update/Upsert/Delete` require `job.MatchField`.

Then expose `POST /api/jobs` in `JobsController` (currently a documented TODO).

## Adding a new module (after PY)

The parser is module-agnostic — it works on any `IFI-X8...` file with the `#H` band.
To onboard WM/OM/AM: import those files via `POST /api/templates/import` (or a seeder),
verify with a parse test on one representative file, and check edge cases in its header band.

## Seeding the PY catalog (suggested first task)

Add a one-off seeder (an `IHostedService` run behind a flag, or a CLI `dotnet run -- seed`)
that walks `Interface Template/.../PY-Payroll/`, calls `ITemplateParser.Parse`, and saves
each `TemplateFile`. Until then, import files one at a time via the API endpoint.

## Gotchas

- **Legacy `.xls`** needs NPOI's HSSF — EPPlus alone won't read them.
- NPOI cell text: always go through `DataFormatter.FormatCellValue` (handles dates/numbers).
- Don't trust column *names* in OG files to be unique or clean — trim and expect duplicates.
- Customer data must not be committed; keep it under git-ignored `storage/`.
