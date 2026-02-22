# Changelog

All notable changes to VitalDraft Solutions will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

## [1.0.0] — 2024-02-22

### Added
- Initial release
- Client → Project → Discipline three-level entity hierarchy
- Real-time session tracker with 30-second heartbeat (crash recovery)
- Four-level analytical dashboards (Global, Client, Project, Discipline)
- LiveCharts2 bar, line and pie charts
- Session CRUD with manual time entry
- Export to Excel (.xlsx) via EPPlus 7
- Export to PDF via QuestPDF
- Backup/restore as `.vtd` (zip) archive
- System tray minimization with Hardcodet.NotifyIcon.Wpf
- Settings panel (profile, application, backup, invoicing)
- Windows startup registry integration
- Material Design dark theme
- Serilog file logging with daily rolling
- EF Core 8 + SQLite with cascading deletes
- WiX v4 installer
- xUnit unit tests for core services

### Architecture
- MVVM with CommunityToolkit.Mvvm source generators
- Microsoft.Extensions.DependencyInjection container
- Scoped DbContext per operation; singleton TrackerService
- Repository pattern for data access
- DTO mapping in service layer (no EF entities in UI)
