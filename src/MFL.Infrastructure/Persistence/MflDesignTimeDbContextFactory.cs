using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MFL.Infrastructure.Persistence;

internal sealed class MflDesignTimeDbContextFactory
    : IDesignTimeDbContextFactory<MflDbContext>
{
    public MflDesignTimeDbContextFactory()
    {
    }

    public MflDbContext CreateDbContext(string[] args)
    {
        SqliteProviderGuard.EnsureReady();

        var options = new DbContextOptionsBuilder<MflDbContext>()
            .UseSqlite("Data Source=:memory:;Pooling=False")
            .Options;

        return new MflDbContext(options);
    }
}