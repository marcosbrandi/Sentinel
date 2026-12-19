using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sentinel.Domain.Entities;

namespace Sentinel.Infrastructure.Persistence.Configurations;

public sealed class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
{
    public void Configure(EntityTypeBuilder<ApiKey> builder)
    {
        EntityConfiguration.ConfigureBase(builder);
        builder.ToTable("api_keys");
        builder.Property(apiKey => apiKey.Name).HasMaxLength(256).IsRequired();
        // Hash only, never the plain key (Q16/D4).
        builder.Property(apiKey => apiKey.KeyHash).HasMaxLength(64).IsRequired();
        builder.Property(apiKey => apiKey.KeyPrefix).HasMaxLength(32).IsRequired();
        builder.HasOne<Workspace>().WithMany()
            .HasForeignKey(apiKey => apiKey.WorkspaceId);
        builder.HasIndex(apiKey => apiKey.KeyHash)
            .IsUnique()
            .HasFilter("is_deleted = false");
    }
}
