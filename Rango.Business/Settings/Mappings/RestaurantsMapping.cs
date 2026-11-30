using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rango.Business.Models;

namespace Rango.Business.Settings.Mappings;

public class RestaurantsMapping : IEntityTypeConfiguration<Restaurants>
{
    public void Configure(EntityTypeBuilder<Restaurants> builder)
    {
        builder.ToTable("restaurants");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(r => r.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp without time zone");
    }
}

public class UsersMapping : IEntityTypeConfiguration<Users>
{
    public void Configure(EntityTypeBuilder<Users> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.RestaurantId).HasColumnName("restaurant_id");
        builder.Property(u => u.FullName).HasColumnName("fullname").HasMaxLength(255).IsRequired();
        builder.Property(u => u.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
        builder.Property(u => u.Role).HasColumnName("role").HasConversion<string>().HasMaxLength(80);

        builder.HasIndex(u => new { u.RestaurantId, u.Email }).IsUnique();

        builder.HasOne(u => u.Restaurant)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RestaurantId);
    }
}
