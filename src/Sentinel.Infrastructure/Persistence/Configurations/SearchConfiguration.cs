using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sentinel.Domain.Entities;

namespace Sentinel.Infrastructure.Persistence.Configurations;

public sealed class SearchConfiguration : IEntityTypeConfiguration<Search>
{
    public void Configure(EntityTypeBuilder<Search> builder)
    {
        EntityConfiguration.ConfigureBase(builder);
        builder.ToTable("searches");
        builder.Property(search => search.Name).HasMaxLength(256).IsRequired();
        builder.Property(search => search.ThresholdCurrency).HasMaxLength(3).IsRequired();
        builder.Property(search => search.PriceDropThresholdPercent).HasPrecision(9, 4);
        builder.Property(search => search.PriceDropThresholdAmount).HasPrecision(19, 4);
        builder.Property(search => search.Status).HasConversion<string>().HasMaxLength(32);
        builder.HasOne<Workspace>().WithMany()
            .HasForeignKey(search => search.WorkspaceId);
        // Q3: Collection is optional.
        builder.HasOne<Collection>().WithMany()
            .HasForeignKey(search => search.CollectionId)
            .IsRequired(false);
        builder.HasIndex(search => new { search.WorkspaceId, search.Status });
    }
}
