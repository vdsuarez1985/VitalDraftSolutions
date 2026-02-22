using Microsoft.EntityFrameworkCore;
using VitalDraft.Data;
using VitalDraft.Data.Repositories;
using VitalDraft.Core.Services;
using Xunit;

namespace VitalDraft.Tests;

public class ClientServiceTests : IDisposable
{
    private readonly VitalDraftDbContext _db;
    private readonly ClientService _sut;

    public ClientServiceTests()
    {
        var opts = new DbContextOptionsBuilder<VitalDraftDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new VitalDraftDbContext(opts);
        var repo = new ClientRepository(_db);
        _sut = new ClientService(repo, _db);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddClient()
    {
        var client = await _sut.CreateAsync("Test Corp", null, null);

        Assert.NotEqual(0, client.Id);
        Assert.Equal("Test Corp", client.Name);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnOnlyActive()
    {
        await _sut.CreateAsync("Active Client", null, null);
        var archived = await _sut.CreateAsync("Archived Client", null, null);
        await _sut.ArchiveAsync(archived.Id);

        var results = await _sut.GetAllAsync(includeArchived: false);

        Assert.Single(results);
        Assert.Equal("Active Client", results[0].Name);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveClient()
    {
        var client = await _sut.CreateAsync("Delete Me", null, null);
        await _sut.DeleteAsync(client.Id);

        var results = await _sut.GetAllAsync(includeArchived: true);
        Assert.Empty(results);
    }

    public void Dispose() => _db.Dispose();
}

public class SessionServiceTests : IDisposable
{
    private readonly VitalDraftDbContext _db;
    private readonly SessionService _sut;

    public SessionServiceTests()
    {
        var opts = new DbContextOptionsBuilder<VitalDraftDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new VitalDraftDbContext(opts);
        _sut = new SessionService(_db);
    }

    [Fact]
    public async Task CreateManualAsync_ShouldComputeDuration()
    {
        // Seed discipline
        var client = new VitalDraft.Data.Entities.Client { Name = "C" };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var project = new VitalDraft.Data.Entities.Project { ClientId = client.Id, Name = "P" };
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        var disc = new VitalDraft.Data.Entities.ProjectDiscipline { ProjectId = project.Id, Name = "D" };
        _db.ProjectDisciplines.Add(disc);
        await _db.SaveChangesAsync();

        var start = new DateTime(2024, 1, 1, 9, 0, 0, DateTimeKind.Utc);
        var end   = new DateTime(2024, 1, 1, 10, 30, 0, DateTimeKind.Utc);

        var session = await _sut.CreateManualAsync(disc.Id, start, end, "Test session");

        Assert.Equal(90m, session.DurationMinutes);
        Assert.Equal(1.5m, session.DurationHours);
    }

    public void Dispose() => _db.Dispose();
}
