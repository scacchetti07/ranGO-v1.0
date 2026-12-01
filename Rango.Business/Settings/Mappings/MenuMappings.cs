using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rango.Business.Models;

namespace Rango.Business.Settings.Mappings;

public class MenusMapping : IEntityTypeConfiguration<Menus>
{
    public void Configure(EntityTypeBuilder<Menus> builder)
    {
        builder.ToTable("menus");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.Name).HasColumnName("name").HasMaxLength(255);
        builder.Property(m => m.RestaurantId).HasColumnName("restaurant_id");

        builder.HasIndex(m => m.RestaurantId).IsUnique();
        builder.HasOne(m => m.Restaurant)
            .WithMany(r => r.Menus)
            .HasForeignKey(m => m.RestaurantId);
    }
}

public class CategoriesMapping : IEntityTypeConfiguration<Categories>
{
    public void Configure(EntityTypeBuilder<Categories> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp without time zone");
    }
}

public class DishesMapping : IEntityTypeConfiguration<Dishes>
{
    public void Configure(EntityTypeBuilder<Dishes> builder)
    {
        builder.ToTable("dishes");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id).HasColumnName("id");
        builder.Property(d => d.MenuId).HasColumnName("menu_id");
        builder.Property(d => d.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(d => d.PhotoUrl).HasColumnName("photo_url").HasMaxLength(80);
        builder.Property(d => d.Price).HasColumnName("price").HasPrecision(10, 2);
        builder.Property(d => d.CategoryId).HasColumnName("category_id");
        builder.Property(d => d.IsAvailable).HasColumnName("is_available");
        builder.Property(d => d.IsDeleted).HasColumnName("is_deleted");
        builder.Property(d => d.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp without time zone");
        builder.Property(d => d.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp without time zone");
        builder.Property(d => d.Description).HasColumnName("description");

        builder.HasOne(d => d.Menu)
            .WithMany(m => m.Dishes)
            .HasForeignKey(d => d.MenuId);

        builder.HasOne(d => d.Category)
            .WithMany()
            .HasForeignKey(d => d.CategoryId);

        builder.HasMany(d => d.Ingredients)
            .WithOne(i => i.Dish)
            .HasForeignKey(i => i.DishId);
    }
}

public class DishProductsMapping : IEntityTypeConfiguration<DishProducts>
{
    /// <summary>
    /// O Id é gerado no código (ValueGeneratedNever): assim um ingrediente novo em um prato já rastreado
    /// vira INSERT, e não UPDATE.
    /// </summary>
    public void Configure(EntityTypeBuilder<DishProducts> builder)
    {
        builder.ToTable("dish_products");
        builder.HasKey(dp => dp.Id);
        builder.Property(dp => dp.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(dp => dp.DishId).HasColumnName("dish_id");
        builder.Property(dp => dp.ProductId).HasColumnName("product_id");
        builder.Property(dp => dp.Quantity).HasColumnName("quantity").HasPrecision(10, 2);
        builder.Property(dp => dp.Measure).HasColumnName("measure").HasConversion<string>().HasMaxLength(255);

        builder.HasOne(dp => dp.Product)
            .WithMany()
            .HasForeignKey(dp => dp.ProductId);
    }
}

public class OrdersMapping : IEntityTypeConfiguration<Orders>
{
    public void Configure(EntityTypeBuilder<Orders> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.TableNumber).HasColumnName("table_number").HasMaxLength(3).IsRequired();
        builder.Property(o => o.UserId).HasColumnName("user_id");
        builder.Property(o => o.Details).HasColumnName("details").IsRequired();
        builder.Property(o => o.Total).HasColumnName("total").HasPrecision(10, 2);
        builder.Property(o => o.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(255);
        builder.Property(o => o.IsDeleted).HasColumnName("is_deleted");

        builder.HasOne(o => o.Waiter)
            .WithMany()
            .HasForeignKey(o => o.UserId);

        builder.HasMany(o => o.Dishes)
            .WithMany(d => d.Orders)
            .UsingEntity<Dictionary<string, object>>(
                "orders_dishes",
                right => right.HasOne<Dishes>().WithMany().HasForeignKey("dish_id"),
                left => left.HasOne<Orders>().WithMany().HasForeignKey("order_id"),
                join =>
                {
                    join.ToTable("orders_dishes");
                    join.HasKey("order_id", "dish_id");
                });
    }
}
