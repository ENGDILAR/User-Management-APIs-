using ApostropheTask.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApostropheTask.Data
{
    public class AppDbContext :DbContext
    {
       public AppDbContext(DbContextOptions options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<clsPerson>()
                .HasOne(p => p.user)
                .WithOne(u => u.person)
                .HasForeignKey<clsPerson>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<clsAdmin>()
                .HasOne(a => a.user)
                .WithOne(u => u.admin)
                .HasForeignKey<clsAdmin>(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        public DbSet<clsUser> users { get; set; }
        public DbSet<clsPerson> people { get; set; }
        public DbSet<clsAdmin> admins { get; set; }
    }
}
