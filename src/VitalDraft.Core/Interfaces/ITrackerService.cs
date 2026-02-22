using VitalDraft.Core.Models;

namespace VitalDraft.Core.Interfaces;

public interface ITrackerService
{
    ActiveSessionInfo Current { get; }
    bool IsRunning { get; }

    event EventHandler<ActiveSessionInfo> SessionChanged;
    event EventHandler<TimeSpan> Tick;

    Task StartAsync(int disciplineId, string? notes = null, CancellationToken ct = default);
    Task<SessionDto> StopAsync(string? notes = null, CancellationToken ct = default);
    Task HeartbeatAsync(CancellationToken ct = default);
    Task<ActiveSessionInfo?> RecoverCrashedSessionAsync(CancellationToken ct = default);
    void Cancel();
}
