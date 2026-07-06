using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Persistence.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts");

        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(c => c.Itens)
            .WithOne()
            .HasForeignKey(i => i.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Itens).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsOne(c => c.Cupom, cupom =>
        {
            cupom.Property(c => c.CouponCode).HasColumnName("CupomCouponCode").HasMaxLength(50);
            cupom.Property(c => c.Expiration).HasColumnName("CupomExpiration").HasColumnType("timestamptz");
            cupom.Property(c => c.DiscountValue).HasColumnName("CupomDiscountValue").HasColumnType("numeric(10,2)");
            cupom.Property(c => c.DiscountType).HasColumnName("CupomDiscountType").HasConversion<string>().HasMaxLength(20);
        });
    }
}
