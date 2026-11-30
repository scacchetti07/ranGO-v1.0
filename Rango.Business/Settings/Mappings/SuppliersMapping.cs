using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rango.Business.Models;

namespace Rango.Business.Settings.Mappings;

public class SuppliersMapping : IEntityTypeConfiguration<Suppliers>
{
    public void Configure(EntityTypeBuilder<Suppliers> builder)
    {
        builder.ToTable("suppliers");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.Cnpj).HasColumnName("cnpj").HasColumnType("char(14)").IsRequired();
        builder.Property(s => s.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        builder.Property(s => s.LegalName).HasColumnName("legal_name").HasMaxLength(255).IsRequired();
        builder.Property(s => s.DisplayName).HasColumnName("display_name").HasMaxLength(255).IsRequired();
        builder.Property(s => s.PhoneNumber).HasColumnName("phone_number").HasMaxLength(13).IsRequired();
        builder.Property(s => s.Deadline).HasColumnName("deadline");
        builder.Property(s => s.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.RestaurantId).HasColumnName("restaurant_id");
        builder.Property(s => s.IsDeleted).HasColumnName("is_deleted");

        builder.HasOne(s => s.Restaurant)
            .WithMany()
            .HasForeignKey(s => s.RestaurantId);

        builder.HasMany(s => s.Addresses)
            .WithMany(a => a.Suppliers)
            .UsingEntity<Dictionary<string, object>>(
                "supplier_addresses",
                right => right.HasOne<Addresses>().WithMany().HasForeignKey("address_id"),
                left => left.HasOne<Suppliers>().WithMany().HasForeignKey("supplier_id"),
                join =>
                {
                    join.ToTable("supplier_addresses");
                    join.HasKey("supplier_id", "address_id");
                });
    }
}

public class AddressesMapping : IEntityTypeConfiguration<Addresses>
{
    public void Configure(EntityTypeBuilder<Addresses> builder)
    {
        builder.ToTable("addresses");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.Cep).HasColumnName("cep").HasColumnType("char(8)").IsRequired();
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(a => a.Neighboorhood).HasColumnName("neighboorhood").HasMaxLength(255).IsRequired();
        builder.Property(a => a.City).HasColumnName("city").HasMaxLength(100).IsRequired();
        builder.Property(a => a.Country).HasColumnName("country").HasMaxLength(80).IsRequired();
        builder.Property(a => a.Complement).HasColumnName("complement").HasMaxLength(255);
        builder.Property(a => a.Number).HasColumnName("number").HasMaxLength(5).IsRequired();
    }
}
