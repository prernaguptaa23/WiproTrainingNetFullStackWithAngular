using ClothModels;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace ClothRepository;

public class EcomDbContext : DbContext
{
    public EcomDbContext(DbContextOptions<EcomDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Cart => Set<Cart>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Product>()
    .Property(p => p.Price)
    .HasPrecision(18, 2);  // e.g., 18 digits, 2 decimal places

        b.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasPrecision(18, 2);

        //b.Entity<Product>().Property(p => p.Name).IsRequired();
        //b.Entity<Customer>().Property(c => c.Email).IsRequired();

        //// one product per customer in cart
        //b.Entity<Cart>()
        // .HasIndex(ci => new { ci.CustomerId, ci.ProductId })
        // .IsUnique();
    }
}
