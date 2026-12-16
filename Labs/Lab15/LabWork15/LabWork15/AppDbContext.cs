using Microsoft.EntityFrameworkCore;

namespace LabWork15
{
    public class AppDbContext : DbContext
    {
        public DbSet<KeyModel> Keys { get; set; }
        public DbSet<LicenseModel> Licenses { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KeyModel>()
                .HasKey(k => k.KeyId);

            modelBuilder.Entity<LicenseModel>()
                .HasKey(k => k.LicenseId);

            modelBuilder.Entity<LicenseModel>()
                .HasMany<KeyModel>()
                .WithOne(k => k.LicenseModel);
        }
    }
}
