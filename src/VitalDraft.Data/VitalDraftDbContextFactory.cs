using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VitalDraft.Data;

/// <summary>Used by EF Core CLI tools for migrations.</summary>
public class VitalDraftDbContextFactory : IDesignTimeDbContextFactory<VitalDraftDbContext>
{
    public VitalDraftDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<VitalDraftDbContext>();
        optionsBuilder.UseSqlite("Data Source=vitaldraft_design.db");
        return new VitalDraftDbContext(optionsBuilder.Options);
    }
}
