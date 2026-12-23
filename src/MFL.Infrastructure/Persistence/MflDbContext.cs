using Microsoft.EntityFrameworkCore;
using MFL.Domain.Entities;

namespace MFL.Infrastructure.Persistence;

internal sealed class MflDbContext : DbContext
{
    public MflDbContext(
        DbContextOptions<MflDbContext> options)
        : base(options)
    {
    }

    public DbSet<ForensicCase> Cases =>
        Set<ForensicCase>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var entity = modelBuilder.Entity<ForensicCase>();

        entity.ToTable("Cases", table =>
        {
            table.HasCheckConstraint(
                "CK_Cases_Code",
                "length(\"Code\") BETWEEN 1 AND 40");

            table.HasCheckConstraint(
                "CK_Cases_Purpose",
                "length(\"Purpose\") BETWEEN 1 AND 500");

            table.HasCheckConstraint(
                "CK_Cases_ResponsibleId",
                "length(\"ResponsibleId\") BETWEEN 1 AND 128");

            table.HasCheckConstraint(
                "CK_Cases_Status",
                "\"Status\" IN ('Draft', 'Active', " +
                "'Suspended', 'UnderReview', 'Closed')");
        });

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Id)
            .ValueGeneratedNever();

        entity.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(40);

        entity.HasIndex(x => x.Code)
            .IsUnique();

        entity.Property(x => x.Purpose)
            .IsRequired()
            .HasMaxLength(500);

        entity.Property(x => x.ResponsibleId)
            .IsRequired()
            .HasMaxLength(128);

        entity.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        entity.Property(x => x.CreatedAtUtc)
            .IsRequired();
    }
}