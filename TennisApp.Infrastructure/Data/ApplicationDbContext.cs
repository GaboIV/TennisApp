using Microsoft.EntityFrameworkCore;
using TennisApp.Domain.Entities;

namespace TennisApp.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Player> Players { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Player entity
            modelBuilder.Entity<Player>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Country).IsRequired().HasMaxLength(50);
                entity.Property(p => p.BirthDate).IsRequired();
                entity.Property(p => p.Ranking).IsRequired();
                entity.Property(p => p.IsActive).IsRequired();
            });
        }
    }
}