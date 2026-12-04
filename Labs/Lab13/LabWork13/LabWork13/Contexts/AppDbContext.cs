using LabWork13.Models;
using Microsoft.EntityFrameworkCore;

namespace LabWork13.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            => Database.EnsureCreated();
        public DbSet<User> Users { get; set; } = null!;
    }
}
