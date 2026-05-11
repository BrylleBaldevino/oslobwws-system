using Microsoft.EntityFrameworkCore;
using SmartTourism.Models;

namespace SmartTourism.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<TourPackage> TourPackages { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User unique email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Booking unique reference number
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.ReferenceNumber)
                .IsUnique();

            // User -> Bookings (1-to-many)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // TourPackage -> Bookings (1-to-many)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.TourPackage)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TourPackageId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> Feedbacks (1-to-many)
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.User)
                .WithMany(u => u.Feedbacks)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> Feedbacks (1-to-many)
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Booking)
                .WithMany(b => b.Feedbacks)
                .HasForeignKey(f => f.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // TourPackage -> Feedbacks (1-to-many)
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.TourPackage)
                .WithMany(t => t.Feedbacks)
                .HasForeignKey(f => f.TourPackageId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> Notifications (1-to-many)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal precision
            modelBuilder.Entity<TourPackage>()
                .Property(t => t.PricePerPerson)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalAmount)
                .HasPrecision(10, 2);
        }
    }
}
