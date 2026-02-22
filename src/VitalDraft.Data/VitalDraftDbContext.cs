using Microsoft.EntityFrameworkCore;
using VitalDraft.Data.Entities;

namespace VitalDraft.Data;

public class VitalDraftDbContext : DbContext
{
    public VitalDraftDbContext(DbContextOptions<VitalDraftDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectDiscipline> ProjectDisciplines => Set<ProjectDiscipline>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<ActiveSession> ActiveSessions => Set<ActiveSession>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Client
        modelBuilder.Entity<Client>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.ContactInfo).HasMaxLength(500);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("datetime('now')");
        });

        // Project
        modelBuilder.Entity<Project>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(300);
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("datetime('now')");
            e.HasOne(x => x.Client)
             .WithMany(x => x.Projects)
             .HasForeignKey(x => x.ClientId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ProjectDiscipline
        modelBuilder.Entity<ProjectDiscipline>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.AgreedPrice).HasColumnType("decimal(18,2)");
            e.Property(x => x.EstimatedHours).HasColumnType("decimal(10,2)");
            e.Property(x => x.CreatedAt).HasDefaultValueSql("datetime('now')");
            e.HasOne(x => x.Project)
             .WithMany(x => x.Disciplines)
             .HasForeignKey(x => x.ProjectId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Session
        modelBuilder.Entity<Session>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.DurationMinutes).HasColumnType("decimal(10,4)");
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("datetime('now')");
            e.HasOne(x => x.ProjectDiscipline)
             .WithMany(x => x.Sessions)
             .HasForeignKey(x => x.ProjectDisciplineId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ActiveSession (singleton row)
        modelBuilder.Entity<ActiveSession>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Notes).HasMaxLength(1000);
        });

        // AppSetting
        modelBuilder.Entity<AppSetting>(e =>
        {
            e.HasKey(x => x.Key);
            e.Property(x => x.Value).HasMaxLength(2000);
        });
    }
}
