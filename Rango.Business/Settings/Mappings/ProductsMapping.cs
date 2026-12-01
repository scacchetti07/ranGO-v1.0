using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rango.Business.Models;

namespace Rango.Business.Settings.Mappings;

public class ProductsMapping : IEntityTypeConfiguration<Products>
{
    public void Configure(EntityTypeBuilder<Products> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.Gtin).HasColumnName("gtin").HasMaxLength(14);
        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(p => p.Description).HasColumnName("description");
        builder.Property(p => p.Price).HasColumnName("price").HasPrecision(10, 2);
        builder.Property(p => p.Measure).HasColumnName("measure").HasConversion<string>().HasMaxLength(3);
        builder.Property(p => p.Validity).HasColumnName("validity");
        builder.Property(p => p.Total).HasColumnName("total").HasPrecision(10, 2);
        builder.Property(p => p.RestaurantId).HasColumnName("restaurant_id");
        builder.Property(p => p.IsDeleted).HasColumnName("is_deleted");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp without time zone");
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp without time zone");

        builder.HasOne(p => p.Restaurant)
            .WithMany(r => r.Products)
            .HasForeignKey(p => p.RestaurantId);

        builder.HasMany(p => p.Limits)
            .WithOne(l => l.Product)
            .HasForeignKey(l => l.ProductId);

        builder.HasMany(p => p.Suppliers)
            .WithMany(s => s.Products)
            .UsingEntity<Dictionary<string, object>>(
                "suppliers_products",
                right => right.HasOne<Suppliers>().WithMany().HasForeignKey("supplier_id"),
                left => left.HasOne<Products>().WithMany().HasForeignKey("product_id"),
                join =>
                {
                    join.ToTable("suppliers_products");
                    join.HasKey("supplier_id", "product_id");
                });
    }
}

public class ProductLimitsMapping : IEntityTypeConfiguration<ProductLimits>
{
    /// <summary>
    /// O Id é gerado no código (ValueGeneratedNever): assim um limite novo em um produto já rastreado
    /// vira INSERT, e não UPDATE.
    /// </summary>
    public void Configure(EntityTypeBuilder<ProductLimits> builder)
    {
        builder.ToTable("products_limits");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(l => l.ProductId).HasColumnName("product_id");
        builder.Property(l => l.MinLimit).HasColumnName("min_limit").HasPrecision(10, 2);
        builder.Property(l => l.MaxLimit).HasColumnName("max_limit").HasPrecision(10, 2);
        builder.Property(l => l.Context).HasColumnName("context").HasConversion<string>().HasMaxLength(255);
    }
}
