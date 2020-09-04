using Microsoft.EntityFrameworkCore;
using OnHoly.Common.Entities;

namespace OnHoly.Web.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<Camp> Camps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Camp>()
                .HasIndex(t => t.Name)
                .IsUnique();
        }
    }
}
