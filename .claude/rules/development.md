---
paths:
  - "src/**/*"
  - "**/*.cs"
  - "**/*.cshtml"
  - "**/*.csproj"
  - "*.sln"
  - "Dockerfile"
---

# Web Development

## Build & Run Commands

```bash
# Build solution
dotnet build futr.sln

# Run web application (from repo root)
dotnet run --project src/futr/futr.csproj

# Run with auto-restart on code changes (VS Code task "watch")
cd src/futr && DOTNET_WATCH_RESTART_ON_RUDE_EDIT=1 dotnet watch run --launch-profile http --non-interactive

# Run all tests
dotnet test futr.sln

# Run specific test project
dotnet test src/futr.Test/futr.Test.csproj
dotnet test src/JsonPath.Test/JsonPath.Test.csproj

# Docker build & run
docker build -t futr .
docker run -p 80:80 futr
```

## Local Dev Server

The user and Claude share one local server on http://localhost:5000, controlled with the scripts in `tools/server/`:

```bash
tools/server/run       # start dotnet watch detached (survives terminal and Claude session end), waits until it answers
tools/server/stop      # stop watcher, app, MSBuild nodes and anything on port 5000; frees the port and bin/ locks
tools/server/restart   # stop + run
tools/server/status    # show processes and whether the server answers
```

- Log: `.run/futr.log`. Logic: `tools/server/server.ps1` (PowerShell users: `tools\server\server.ps1 start|stop|restart|status`).
- Code changes are applied automatically (hot reload or auto-restart). Data changes in `data/` need `/Reload`.
- Claude: use `tools/server/run` instead of a background `dotnet run`/`dotnet watch` (those die with the session timeout). Run `tools/server/stop` before `dotnet build`/`dotnet test` if locked binaries get in the way, and `tools/server/run` afterwards.
- F5 debugging in VS Code needs port 5000: `tools/server/stop` first.

## Views of the Data

- Entries of the universes are verified (`verifiedBy` in the info.yaml) or only researched. `FutrData` loads one view (`DataView.Verified`, `Unverified`, `All`) and drops the rest in `ApplyView`; without a view it keeps everything, rejected entries too.
- `FutrApp.Data` is the data of the view of the current request (`?view=`, cookie `futr-view`, middleware in `Program.cs`), Verified by default. Pages keep using `App.Data`. Tools that work on the files (Image Sorter, Incoming, `Review`) use `App.Full`.
- Each view is loaded when it is first used. `App.Reload()` (also `/Reload`) marks all of them stale.
- Mark and editorial menu of an entry: partial `_Editorial`, `wwwroot/js/editorial.js`. The menu and `/Incoming` exist only on localhost (`Review.IsAllowed`), the decisions are written by `Review` as text edits of the info.yaml. The views Unverified and All are `noindex`.

## Project Architecture

**ASP.NET Razor Pages web application** (.NET 8) serving civilization statistics from YAML files.

### Solution Structure
- `src/futr/` - Main web application (Razor Pages)
- `src/futr.Test/` - Integration tests (MSTest)
- `src/JsonPath/` - Custom YAML/JSON parsing library
- `src/ConfigSharp/` - Configuration library
- `src/n3q.Tools/` - Utility library

### Data Loading Flow
`FutrData.cs` orchestrates loading from the `data/` folder:
1. Load metric definitions from `data/metrics/*/info.yaml`
2. Load universes from `data/universes/*/info.yaml`
3. For each universe, load civilizations (non-`_` prefixed subfolders)
4. For each civilization, load datapoints (metric values)
5. Load powers from `_powers/` subfolder
6. Validate all referenced metrics exist

### Model Hierarchy
```
BaseModel (common fields: Id, Title, Tags, Order, Tile, Readme, Images, Links, References)
├── Metric (Type, Unit, Range)
├── Universe (Civilizations dict, Powers dict, ShowcaseMetrics)
├── Civilization (Universe ref, Power ref, Date/Year, Datapoints dict)
├── Power (Universe ref)
└── Datapoint (Civilization ref, Metric, Value, Min, Max, Confidence enum)
```

### Key Conventions
- Folder names become entity IDs and URL slugs (use spaces, not underscores)
- `_` prefix folders are special (e.g., `_powers/`)
- File lookup is case-insensitive
- `readme.md` content merged into entity's Readme field
- Images should use HTTPS URLs
- The `order` field controls display sorting (lower values appear first)

