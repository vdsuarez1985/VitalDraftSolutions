# VitalDraft Solutions — Time & Project Manager

A professional WPF desktop application for civil engineering freelancers to track work time organized as **Client → Project → Discipline**.

![Screenshot](docs/screenshot.png)

## Features

- **Time Tracker** — Start/stop sessions with one click; heartbeat every 30 s survives crashes
- **Four-level dashboards** — Global → Client → Project → Discipline with live KPI cards and charts
- **Session Management** — Full CRUD with manual time entry
- **Export** — Excel (EPPlus) and PDF (QuestPDF) reports
- **Backup/Restore** — One-click `.vtd` backup format
- **System Tray** — Minimize to tray, optional Windows startup
- **Dark theme** — MaterialDesign dark palette + custom styles
- **LiveCharts2** — Bar, line and pie charts

## Technology Stack

| Layer | Library |
|---|---|
| UI | WPF (.NET 8) + MaterialDesignInXaml + MahApps.Metro |
| ORM | Entity Framework Core 8 + SQLite |
| Charts | LiveCharts2.WPF |
| Excel | EPPlus 7 |
| PDF | QuestPDF |
| MVVM | CommunityToolkit.Mvvm |
| Tray | Hardcodet.NotifyIcon.Wpf |
| Logging | Serilog |
| Installer | WiX Toolset v4 |

## Project Structure

```
VitalDraftSolutions/
  src/
    VitalDraft.App/       WPF application (UI, ViewModels, App bootstrap)
    VitalDraft.Core/      Business logic, services, DTOs
    VitalDraft.Data/      EF Core entities, DbContext, repositories
    VitalDraft.Tests/     xUnit unit tests
  installer/              WiX v4 installer definition
```

## Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### Build

```bash
cd VitalDraftSolutions
dotnet restore
dotnet build VitalDraftSolutions.sln
```

### Run

```bash
dotnet run --project src/VitalDraft.App
```

On first launch the SQLite database is created automatically in:
`%APPDATA%\VitalDraftSolutions\Data\vitaldraft.db`

Logs are written to:
`%APPDATA%\VitalDraftSolutions\Logs\`

### Run Tests

```bash
dotnet test src/VitalDraft.Tests
```

### Build Installer (WiX v4)

```bash
dotnet publish src/VitalDraft.App -c Release
cd installer
wix build VitalDraftSetup.wxs
```

## Usage Workflow

1. **Add Client** → click "+ Add Client" in the sidebar
2. **Add Project** → navigate to the client dashboard, click "+ Add Project"
3. **Add Discipline** → navigate to the project dashboard, click "+ Add Discipline"
4. **Start tracking** → navigate to a discipline, click "▶ Start Session"
5. **Stop tracking** → click "■ Stop" in the tracker bar
6. **Export** → click "📤 Export" in the bottom sidebar

## Data Model

```
Client (1) ──< Project (n) ──< ProjectDiscipline (n) ──< Session (n)
```

- `Sessions.DurationMinutes` — `decimal(10,4)` for sub-minute precision
- `ProjectDisciplines.EstimatedRate` — calculated as `AgreedPrice / EstimatedHours`
- `ActiveSession` table — singleton row (Id=1) for crash recovery

## License

MIT © 2024 VitalDraft
