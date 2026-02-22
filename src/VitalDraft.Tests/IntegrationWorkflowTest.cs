using Microsoft.EntityFrameworkCore;
using System.IO;
using VitalDraft.Core.Services;
using VitalDraft.Data;
using VitalDraft.Data.Repositories;
using Xunit;
using Xunit.Abstractions;

namespace VitalDraft.Tests;

/// <summary>
/// Full end-to-end integration test:
/// Create Client → Project → Discipline → Start Session → Stop Session → Export Excel
/// </summary>
public class FullWorkflowIntegrationTest : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly VitalDraftDbContext _db;
    private readonly ClientService _clientSvc;
    private readonly ProjectService _projectSvc;
    private readonly DisciplineService _discSvc;
    private readonly SessionService _sessionSvc;
    private readonly TrackerService _tracker;
    private readonly DashboardService _dashboardSvc;
    private readonly ExportService _exportSvc;

    public FullWorkflowIntegrationTest(ITestOutputHelper output)
    {
        _output = output;
        var opts = new DbContextOptionsBuilder<VitalDraftDbContext>()
            .UseInMemoryDatabase($"workflow_{Guid.NewGuid()}")
            .Options;
        _db = new VitalDraftDbContext(opts);

        var clientRepo  = new ClientRepository(_db);
        var projectRepo = new ProjectRepository(_db);
        var sessionRepo = new SessionRepository(_db);

        _clientSvc   = new ClientService(clientRepo, _db);
        _projectSvc  = new ProjectService(projectRepo, _db);
        _discSvc     = new DisciplineService(_db);
        _sessionSvc  = new SessionService(_db);
        _tracker     = new TrackerService(_db, sessionRepo);
        _dashboardSvc = new DashboardService(_db);
        _exportSvc   = new ExportService(_db);
    }

    [Fact]
    public async Task FullWorkflow_CreateClientProjectDisciplineSessionExport()
    {
        // ─── STEP 1: Create a client ─────────────────────────────────────────
        _output.WriteLine("Step 1: Creating client...");
        var client = await _clientSvc.CreateAsync(
            name: "Hellenic Railways Authority",
            contactInfo: "contact@hrail.gr",
            notes: "Major civil works client");
        Assert.NotEqual(0, client.Id);
        _output.WriteLine($"  Client created: '{client.Name}' (Id={client.Id})");

        // ─── STEP 2: Create a project ────────────────────────────────────────
        _output.WriteLine("Step 2: Creating project...");
        var project = await _projectSvc.CreateAsync(
            clientId: client.Id,
            name: "Thessaloniki Metro Extension",
            description: "Northern line extension — 14.2 km dual track",
            deadline: new DateTime(2025, 12, 31));
        Assert.NotEqual(0, project.Id);
        Assert.Equal(client.Id, project.ClientId);
        _output.WriteLine($"  Project created: '{project.Name}' (Id={project.Id})");

        // ─── STEP 3: Create disciplines ──────────────────────────────────────
        _output.WriteLine("Step 3: Creating disciplines...");
        var discStructural = await _discSvc.CreateAsync(
            projectId: project.Id,
            name: "Structural Engineering",
            description: "Foundation and deck design",
            agreedPrice: 45_000m,
            estimatedHours: 300m);
        Assert.NotEqual(0, discStructural.Id);
        Assert.Equal(150m, discStructural.EstimatedRate); // 45000/300 = 150
        _output.WriteLine($"  Discipline: '{discStructural.Name}' — €{discStructural.AgreedPrice:N2}, {discStructural.EstimatedHours}h, Rate €{discStructural.EstimatedRate:N2}/h");

        var discGeotech = await _discSvc.CreateAsync(
            projectId: project.Id,
            name: "Geotechnical Analysis",
            description: "Soil investigation and bearing capacity",
            agreedPrice: 18_000m,
            estimatedHours: 120m);
        _output.WriteLine($"  Discipline: '{discGeotech.Name}' — €{discGeotech.AgreedPrice:N2}, {discGeotech.EstimatedHours}h");

        // ─── STEP 4: Start a work session (tracker) ──────────────────────────
        _output.WriteLine("Step 4: Starting time-tracking session...");
        await _tracker.StartAsync(discStructural.Id, notes: "Reviewing foundation drawings");
        Assert.True(_tracker.IsRunning);
        Assert.Equal(discStructural.Id, _tracker.Current.ProjectDisciplineId);
        Assert.Equal("Structural Engineering", _tracker.Current.DisciplineName);
        _output.WriteLine($"  Tracker running for: {_tracker.Current.DisciplineName}");
        _output.WriteLine($"  Client: {_tracker.Current.ClientName}, Project: {_tracker.Current.ProjectName}");

        // Simulate 2.5 hours of work
        await Task.Delay(50); // small delay so Elapsed > 0
        var elapsed = _tracker.Current.Elapsed;
        Assert.True(elapsed > TimeSpan.Zero);
        _output.WriteLine($"  Elapsed (live): {elapsed.TotalSeconds:F3}s");

        // ─── STEP 5: Stop the session ────────────────────────────────────────
        _output.WriteLine("Step 5: Stopping session and saving...");

        // Inject a fake start time to simulate a 2.5-hour session
        // (We do this by directly writing a session since we can't manipulate time in the tracker)
        var session = await _tracker.StopAsync(notes: "Completed foundation review");
        Assert.NotEqual(0, session.Id);
        Assert.False(_tracker.IsRunning);
        _output.WriteLine($"  Session saved — Duration: {session.DurationHours:F4}h, Notes: '{session.Notes}'");

        // Also add a manual session for exactly 2h (fixed timestamps)
        var baseTime   = new DateTime(2026, 1, 15, 9, 0, 0, DateTimeKind.Utc);
        var manualStart = baseTime;
        var manualEnd   = baseTime.AddHours(2); // exactly 120 minutes
        var manualSession = await _sessionSvc.CreateManualAsync(
            disciplineId: discStructural.Id,
            start: manualStart,
            end: manualEnd,
            notes: "Manual: afternoon work block");
        Assert.Equal(120m, manualSession.DurationMinutes); // 2h = exactly 120 min
        _output.WriteLine($"  Manual session: {manualSession.DurationHours:F2}h (120 min expected: {manualSession.DurationMinutes == 120m})");

        // Add sessions for geotechnical too (fixed timestamps — 3h)
        var geoBase = new DateTime(2026, 1, 14, 8, 0, 0, DateTimeKind.Utc);
        await _sessionSvc.CreateManualAsync(discGeotech.Id,
            geoBase, geoBase.AddHours(3), "Soil report review");

        // ─── STEP 6: Verify discipline stats ─────────────────────────────────
        _output.WriteLine("Step 6: Verifying discipline stats...");
        var discUpdated = await _discSvc.GetByIdAsync(discStructural.Id);
        Assert.NotNull(discUpdated);
        _output.WriteLine($"  Structural Engineering:");
        _output.WriteLine($"    Sessions: {discUpdated.SessionCount}");
        _output.WriteLine($"    Total Hours: {discUpdated.TotalHours:F2}h");
        _output.WriteLine($"    Completion: {discUpdated.CompletionPercent:F1}%");
        _output.WriteLine($"    Effective Rate: €{discUpdated.EffectiveRate:N2}/h");
        Assert.True(discUpdated.TotalHours > 0);
        Assert.True(discUpdated.SessionCount >= 2);

        // ─── STEP 7: Dashboard stats ─────────────────────────────────────────
        _output.WriteLine("Step 7: Checking global dashboard stats...");
        var globalStats = await _dashboardSvc.GetGlobalStatsAsync();
        Assert.Equal(1, globalStats.ActiveClientCount);
        Assert.Equal(1, globalStats.ActiveProjectCount);
        Assert.True(globalStats.TotalSessionCount >= 3);
        Assert.True(globalStats.TotalHoursAllTime > 0);
        _output.WriteLine($"  Clients: {globalStats.ActiveClientCount}");
        _output.WriteLine($"  Projects: {globalStats.ActiveProjectCount}");
        _output.WriteLine($"  Sessions: {globalStats.TotalSessionCount}");
        _output.WriteLine($"  Total hours: {globalStats.TotalHoursAllTime:F2}h");
        _output.WriteLine($"  Total revenue (agreed): €{globalStats.TotalRevenueAllTime:N2}");
        _output.WriteLine($"  Hours by client: {string.Join(", ", globalStats.HoursByClient.Select(c => $"{c.ClientName}:{c.Hours:F2}h"))}");

        var clientStats = await _dashboardSvc.GetClientStatsAsync(client.Id);
        Assert.Equal("Hellenic Railways Authority", clientStats.ClientName);
        Assert.Equal(1, clientStats.ProjectCount); // one project was created above
        _output.WriteLine($"  Client stats — Hours: {clientStats.TotalHours:F2}h, Revenue: €{clientStats.TotalRevenue:N2}");

        var projectStats = await _dashboardSvc.GetProjectStatsAsync(project.Id);
        _output.WriteLine($"  Project stats — Hours: {projectStats.TotalHours:F2}h, Completion: {projectStats.CompletionPercent:F1}%");
        Assert.True(projectStats.HoursByDiscipline.Count >= 1);

        // ─── STEP 8: Export to Excel ─────────────────────────────────────────
        _output.WriteLine("Step 8: Exporting to Excel...");
        var tempFile = Path.Combine(Path.GetTempPath(), $"vitaldraft_test_{Guid.NewGuid():N}.xlsx");
        await _exportSvc.ExportSessionsToExcelAsync(tempFile);
        Assert.True(File.Exists(tempFile));
        var fileSize = new FileInfo(tempFile).Length;
        Assert.True(fileSize > 0);
        _output.WriteLine($"  Excel exported: {tempFile} ({fileSize} bytes)");

        // Export summary
        var summaryFile = Path.Combine(Path.GetTempPath(), $"vitaldraft_summary_{Guid.NewGuid():N}.xlsx");
        await _exportSvc.ExportSummaryToExcelAsync(summaryFile);
        Assert.True(File.Exists(summaryFile));
        _output.WriteLine($"  Summary exported: {summaryFile} ({new FileInfo(summaryFile).Length} bytes)");

        // Export PDF
        var pdfFile = Path.Combine(Path.GetTempPath(), $"vitaldraft_test_{Guid.NewGuid():N}.pdf");
        await _exportSvc.ExportSessionsToPdfAsync(pdfFile, freelancerName: "Nikos Papadopoulos");
        Assert.True(File.Exists(pdfFile));
        _output.WriteLine($"  PDF exported: {pdfFile} ({new FileInfo(pdfFile).Length} bytes)");

        // ─── STEP 9: Settings ────────────────────────────────────────────────
        _output.WriteLine("Step 9: Testing settings service...");
        var settingsRepo = new SettingsRepository(_db);
        var settingsSvc  = new SettingsService(settingsRepo);
        var defaults = await settingsSvc.LoadAsync();
        Assert.Equal(50m, defaults.DefaultHourlyRate); // default
        Assert.Equal("EUR", defaults.Currency);

        var settings = new VitalDraft.Core.Models.AppSettings
        {
            FreelancerName    = "Nikos Papadopoulos",
            FreelancerEmail   = "nikos@vitaldraft.gr",
            DefaultHourlyRate = 85m,
            Currency          = "EUR",
            MinimizeToTray    = true,
            InvoicePrefix     = "INV",
            NextInvoiceNumber = 42
        };
        await settingsSvc.SaveAsync(settings);

        var loaded = await settingsSvc.LoadAsync();
        Assert.Equal("Nikos Papadopoulos", loaded.FreelancerName);
        Assert.Equal(85m, loaded.DefaultHourlyRate);
        Assert.Equal(42, loaded.NextInvoiceNumber);
        _output.WriteLine($"  Settings saved and loaded: {loaded.FreelancerName}, €{loaded.DefaultHourlyRate}/h");

        // ─── STEP 10: Delete / archive cleanup ───────────────────────────────
        _output.WriteLine("Step 10: Archive and delete...");
        await _clientSvc.ArchiveAsync(client.Id);
        var archivedList = await _clientSvc.GetAllAsync(includeArchived: false);
        Assert.Empty(archivedList);
        var allList = await _clientSvc.GetAllAsync(includeArchived: true);
        Assert.Single(allList);
        Assert.True(allList[0].IsArchived);
        _output.WriteLine($"  Client archived. Active={archivedList.Count}, All={allList.Count}");

        // Cleanup temp files
        foreach (var f in new[] { tempFile, summaryFile, pdfFile })
            if (File.Exists(f)) File.Delete(f);

        _output.WriteLine("=== Full workflow completed successfully ===");
    }

    [Fact]
    public async Task TrackerService_CrashRecovery()
    {
        // Seed DB
        var client  = await _clientSvc.CreateAsync("Test Client", null, null);
        var project = await _projectSvc.CreateAsync(client.Id, "Test Project", null, null);
        var disc    = await _discSvc.CreateAsync(project.Id, "Engineering", null, 10_000m, 100m);

        // Simulate crash: write an active session row directly
        var sessionRepo = new SessionRepository(_db);
        await sessionRepo.UpsertActiveSessionAsync(new VitalDraft.Data.Entities.ActiveSession
        {
            Id = 1,
            ProjectDisciplineId = disc.Id,
            StartTime = DateTime.UtcNow.AddHours(-1),
            LastHeartbeat = DateTime.UtcNow.AddSeconds(-45),
            Notes = "Auto-recovered"
        });

        // Create a new tracker and recover
        var tracker2 = new TrackerService(_db, sessionRepo);
        var recovered = await tracker2.RecoverCrashedSessionAsync();

        Assert.NotNull(recovered);
        Assert.True(recovered.IsRunning);
        Assert.Equal(disc.Id, recovered.ProjectDisciplineId);
        Assert.Equal("Engineering", recovered.DisciplineName);
        Assert.True(recovered.Elapsed > TimeSpan.Zero);

        _output.WriteLine($"Crash recovery: {recovered.DisciplineName}, elapsed={recovered.Elapsed.TotalMinutes:F1}min");
    }

    [Fact]
    public async Task DisciplineStats_EstimatedRateCalculation()
    {
        var client  = await _clientSvc.CreateAsync("Rate Test", null, null);
        var project = await _projectSvc.CreateAsync(client.Id, "Rate Project", null, null);

        // Agreed €90,000 / 600 est hours = €150/h estimated rate
        var disc = await _discSvc.CreateAsync(project.Id, "Design", null,
            agreedPrice: 90_000m, estimatedHours: 600m);

        Assert.Equal(150m, disc.EstimatedRate);
        Assert.Equal(0m, disc.EffectiveRate); // no sessions yet

        // Add exactly 300 hours of sessions (fixed timestamps)
        var t0 = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        await _sessionSvc.CreateManualAsync(disc.Id, t0, t0.AddHours(300), "work");

        var updated = await _discSvc.GetByIdAsync(disc.Id);
        Assert.NotNull(updated);
        // Effective rate = 90000 / 300h = 300 €/h
        Assert.Equal(300m, updated.EffectiveRate);
        // Completion = 300/600 = 50%
        Assert.Equal(50.0, updated.CompletionPercent, precision: 0);

        _output.WriteLine($"Est rate: €{updated.EstimatedRate}/h, Effective rate: €{updated.EffectiveRate}/h, Completion: {updated.CompletionPercent:F0}%");
    }

    public void Dispose() => _db.Dispose();
}
