using FoodDeliveryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<MenuItem> MenuItems  { get; set; }
        public DbSet<Order> Orders { get; set; }

    }
}
