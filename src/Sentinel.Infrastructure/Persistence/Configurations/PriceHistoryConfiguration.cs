using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sentinel.Domain.Entities;

namespace Sentinel.Infrastructure.Persistence.Configurations;

public sealed class PriceHistoryConfiguration : IEntityTypeConfiguration<PriceHistory>
{
    public void Configure(EntityTypeBuilder<PriceHistory> builder)
    {
        EntityConfiguration.ConfigureBase(builder);
        builder.ToTable("price_histories");
        builder.Property(history => history.Price).HasPrecision(19, 4);
        builder.Property(history => history.Currency).HasMaxLength(3);
        builder.HasIndex(history => new { history.ListingId, history.ObservedAtUtc });
    }
}
