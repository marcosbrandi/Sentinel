using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sentinel.Domain.Entities;

namespace Sentinel.Infrastructure.Persistence.Configurations;

public sealed class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        EntityConfiguration.ConfigureBase(builder);
        builder.ToTable("listings");
        builder.Property(listing => listing.Provider).HasMaxLength(128).IsRequired();
        builder.Property(listing => listing.ExternalId).HasMaxLength(512).IsRequired();
        builder.Property(listing => listing.Title).HasMaxLength(1024).IsRequired();
        builder.Property(listing => listing.Url).HasMaxLength(2048).IsRequired();
        builder.Property(listing => listing.Currency).HasMaxLength(3);
        builder.Property(listing => listing.CurrentPrice).HasPrecision(19, 4);
        builder.Property(listing => listing.State).HasConversion<string>().HasMaxLength(32);
        builder.HasOne<Search>().WithMany()
            .HasForeignKey(listing => listing.SearchId);
        builder.HasMany(listing => listing.PriceHistory).WithOne()
            .HasForeignKey(history => history.ListingId);
        builder.Navigation(listing => listing.PriceHistory)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        // Q7: identity is provider + external ID, scoped to the Search inbox.
        builder.HasIndex(listing => new { listing.SearchId, listing.Provider, listing.ExternalId })
            .IsUnique()
            .HasFilter("is_deleted = false");
        builder.HasIndex(listing => new { listing.SearchId, listing.State });
    }
}
