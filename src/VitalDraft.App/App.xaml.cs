using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.IO;
using System.Windows;
using VitalDraft.App.ViewModels;
using VitalDraft.App.ViewModels.Dashboard;
using VitalDraft.App.ViewModels.Dialogs;
using VitalDraft.App.Views;
using VitalDraft.App.Views.Dialogs;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Services;
using VitalDraft.Data;
using VitalDraft.Data.Repositories;

namespace VitalDraft.App;

public partial class App : Application
{
    private ServiceProvider? _services;
    private System.Windows.Threading.DispatcherTimer? _heartbeatTimer;

    public static IServiceProvider Services => ((App)Current)._services!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Set up Serilog
        var logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "VitalDraftSolutions", "Logs");
        Directory.CreateDirectory(logDir);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(Path.Combine(logDir, "vitaldraft-.log"), rollingInterval: RollingInterval.Day)
            .CreateLogger();

        Log.Information("VitalDraft Solutions starting up.");

        // Database path
        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "VitalDraftSolutions", "Data");
        Directory.CreateDirectory(dataDir);
        var dbPath = Path.Combine(dataDir, "vitaldraft.db");

        // Build DI container
        var services = new ServiceCollection();

        services.AddDbContext<VitalDraftDbContext>(opts =>
            opts.UseSqlite($"Data Source={dbPath}"));

        // Repositories
        services.AddScoped<ClientRepository>();
        services.AddScoped<ProjectRepository>();
        services.AddScoped<SessionRepository>();
        services.AddScoped<SettingsRepository>();

        // Core services
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IDisciplineService, DisciplineService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ExportService>();
        services.AddScoped<BackupService>(sp =>
        {
            var db = sp.GetRequiredService<VitalDraftDbContext>();
            return new BackupService(db, dbPath);
        });

        // Tracker singleton
        services.AddSingleton<ITrackerService>(sp =>
        {
            var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VitalDraftDbContext>();
            var repo = scope.ServiceProvider.GetRequiredService<SessionRepository>();
            return new TrackerService(db, repo);
        });

        // ViewModels — Dashboard
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<GlobalDashboardViewModel>();
        services.AddTransient<ClientDashboardViewModel>();
        services.AddTransient<ProjectDashboardViewModel>();
        services.AddTransient<DisciplineViewModel>();
        services.AddTransient<SettingsViewModel>();

        // ViewModels — Dialogs
        services.AddTransient<AddClientDialogViewModel>();
        services.AddTransient<AddProjectDialogViewModel>();
        services.AddTransient<AddDisciplineDialogViewModel>();
        services.AddTransient<SessionEditDialogViewModel>();
        services.AddTransient<SessionFinishDialogViewModel>();
        services.AddTransient<ExportDialogViewModel>();

        // Views
        services.AddTransient<MainWindow>();

        _services = services.BuildServiceProvider();

        // Run migrations
        using (var scope = _services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VitalDraftDbContext>();
            await db.Database.MigrateAsync();
        }

        // Check for crashed session
        var tracker = _services.GetRequiredService<ITrackerService>();
        using (var scope = _services.CreateScope())
        {
            var recovered = await tracker.RecoverCrashedSessionAsync();
            if (recovered is not null)
            {
                Log.Information("Recovered crashed session for discipline {DisciplineId}", recovered.ProjectDisciplineId);
            }
        }

        // Start heartbeat timer
        _heartbeatTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(30)
        };
        _heartbeatTimer.Tick += async (_, _) =>
        {
            try { await tracker.HeartbeatAsync(); }
            catch (Exception ex) { Log.Error(ex, "Heartbeat error."); }
        };
        _heartbeatTimer.Start();

        // Show main window
        var mainWindow = _services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _heartbeatTimer?.Stop();
        Log.Information("VitalDraft Solutions shutting down.");
        Log.CloseAndFlush();
        _services?.Dispose();
        base.OnExit(e);
    }
}
