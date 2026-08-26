using Microsoft.EntityFrameworkCore;
using versta_test.Models;
public class AppDbContext : DbContext
{
    
    public DbSet<Order> Orders { get; set; }
    public AppDbContext()
    {
    }
}