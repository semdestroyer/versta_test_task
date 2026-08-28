using Microsoft.EntityFrameworkCore;
using versta_test.Models;

namespace versta_test.Data;
public class AppDbContext : DbContext
{
    
    public DbSet<Order> Orders { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

   protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Order>().ToTable("Order");
            

        }
}
