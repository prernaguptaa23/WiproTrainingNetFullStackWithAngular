using Microsoft.EntityFrameworkCore;

namespace CoreRazorApp.Models
{
    public class OrgContext : DbContext
    {
        public OrgContext(DbContextOptions<OrgContext> options):base(options)
        {
              
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Configure entity using Fluent API
            modelBuilder.Entity<OrgLocation>(entity =>
            {
                entity.HasKey(e => new { e.OrgId, e.LocationId });  //composite primary key

            });
        }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<OrgLocation> OrgLocations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
