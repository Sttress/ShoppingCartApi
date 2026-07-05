using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Persistence.Configurations;

public class CupomConfiguration : IEntityTypeConfiguration<Cupom>
{
    public void Configure(EntityTypeBuilder<Cupom> builder)
    {
        builder.ToTable("Cupons");
        builder.Property(c => c.CouponCode).IsRequired().HasMaxLength(50);
        builder.HasIndex(c => c.CouponCode).IsUnique();
        builder.Property(c => c.DiscountValue).HasColumnType("numeric(10,2)");
        builder.Property(c => c.DiscountType).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.Expiration).IsRequired().HasColumnType("timestamptz");
    }
}
