using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccessLayer.Contexts
{
    public class NotificationContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=notificationdb;Username=postgres;Password=postgres");
        }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<EmailNotification> EmailNotifications { get; set; }
        public DbSet<SMSNotification> SMSNotifications { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(u =>
            {
                u.HasKey(u => u.Id).HasName("PK_User_Id");
            });
            modelBuilder.Entity<Notification>(n =>
            {
                n.HasKey(n => n.Id).HasName("PK_Notification_Id");

                n.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .HasConstraintName("FK_Notification_User")
                .OnDelete(DeleteBehavior.Restrict);

                n.HasDiscriminator<string>("NotificationType")
                .HasValue<EmailNotification>("Email Notif")
                .HasValue<SMSNotification>("SMS Notif");

                n.Ignore(n => n.TypeOfNotification);
            });

            modelBuilder.Entity<EmailNotification>();
            modelBuilder.Entity<SMSNotification>();
        }
    }
}
