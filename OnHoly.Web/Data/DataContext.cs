using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnHoly.Web.Data.Entities;

namespace OnHoly.Web.Data
{
    public class DataContext : IdentityDbContext<User>

    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<Camp> Camps { get; set; }

        public DbSet<Church> Churches { get; set; }

        public DbSet<District> Districts { get; set; }

        public DbSet<Profession> Professions { get; set; }

        public DbSet<Meeting> Meetings { get; set; }

        public DbSet<Assistance> Assistances { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Camp>(cp =>
            {
                cp.HasIndex("Name").IsUnique();
                cp.HasMany(c => c.Districts).WithOne(d => d.Camp).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Church>(ch =>
            {
                ch.HasIndex("Name", "DistrictId").IsUnique();
                ch.HasOne(c => c.District).WithMany(d => d.Churches).OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<District>(dt =>
            {
                dt.HasIndex("Name", "CampId").IsUnique();
                dt.HasOne(d => d.Camp).WithMany(c => c.Districts).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Profession>()
            .HasIndex(t => t.Name)
            .IsUnique();

            modelBuilder.Entity<Assistance>()
           .HasIndex(t => t.Id)
           .IsUnique();

            modelBuilder.Entity<Meeting>(mt =>
            {
                mt.HasIndex("Date").IsUnique();
                mt.HasMany(c => c.Assistances).WithOne(d => d.Meeting).OnDelete(DeleteBehavior.Cascade);
            });
          

        }
    }
}
