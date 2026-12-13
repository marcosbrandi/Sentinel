using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sentinel.Domain.Entities;

namespace Sentinel.Infrastructure.Persistence.Configurations;

public sealed class CollectionConfiguration : IEntityTypeConfiguration<Collection>
{
    public void Configure(EntityTypeBuilder<Collection> builder)
    {
        EntityConfiguration.ConfigureBase(builder);
        builder.ToTable("collections");
        builder.Property(collection => collection.Name).HasMaxLength(256).IsRequired();
        builder.HasOne<Workspace>().WithMany()
            .HasForeignKey(collection => collection.WorkspaceId);
        builder.HasIndex(collection => new { collection.WorkspaceId, collection.Name })
            .IsUnique()
            .HasFilter("is_deleted = false");
    }
}
