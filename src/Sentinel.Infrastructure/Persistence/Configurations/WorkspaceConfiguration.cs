using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sentinel.Domain.Entities;

namespace Sentinel.Infrastructure.Persistence.Configurations;

public sealed class WorkspaceConfiguration : IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        EntityConfiguration.ConfigureBase(builder);
        builder.ToTable("workspaces");
        builder.Property(workspace => workspace.Issuer).HasMaxLength(512).IsRequired();
        builder.Property(workspace => workspace.Subject).HasMaxLength(512).IsRequired();
        builder.Property(workspace => workspace.TimeZoneId).HasMaxLength(128).IsRequired();
        // Q1/Q2: exactly one live Workspace per validated iss + sub.
        builder.HasIndex(workspace => new { workspace.Issuer, workspace.Subject })
            .IsUnique()
            .HasFilter("is_deleted = false");
    }
}
