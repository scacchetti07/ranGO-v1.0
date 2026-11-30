using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Rango.Business.Interfaces.Settings;
using Rango.Business.Models;

namespace Rango.Business.Settings;

public class RangoContext : DbContext, IUnitOfWork
{
    private IDbContextTransaction? _transaction;
    public RangoContext(DbContextOptions<RangoContext> options) : base(options) { }

    public DbSet<Users> Users { get; set; }
    public DbSet<Dishes> Dishes { get; set; }
    public DbSet<Products> Products { get; set; }
    public DbSet<Restaurants> Restaurants { get; set; }
    public DbSet<Suppliers> Suppliers { get; set; }
    public DbSet<Orders> Orders { get; set; }
    public DbSet<Addresses> Addresses { get; set; }
    public DbSet<ProductLimits> ProductLimits { get; set; }
    public DbSet<Menus> Menus { get; set; }
    public DbSet<DishProducts> DishProducts { get; set; }
    public DbSet<Categories> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mapeamentos (tabelas/colunas snake_case do banco) em Settings/Mappings
        // TODO: Mapear dishes, menu, orders, orders_dishes, category_id e dish_products conforme o schema do banco.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RangoContext).Assembly);
    }

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        _transaction = await Database.BeginTransactionAsync(ct);
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null) return;

        await _transaction.CommitAsync(ct);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null) return;

        await _transaction.RollbackAsync(ct);
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
