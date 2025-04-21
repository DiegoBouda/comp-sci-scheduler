using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Scheduler
{
    public class SchedulerContext : DbContext
    {
        private const string dbHost = "cspostgres.dawsoncollege.qc.ca";
        private const string dbDatabase = "scheduler_fengchi_vini_diego";
        private const int dbPort = 5432;
        private string dbUsername;
        private string dbPassword;

        public SchedulerContext()
        {
            dbUsername = Environment.GetEnvironmentVariable("POSTGRES_USER_NAME");
            dbPassword = Environment.GetEnvironmentVariable("POSTGRES_USER_PASSWORD");
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Account> Accounts { get; set; }
        public virtual DbSet<Staff> Staff { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<CheckIn> CheckIns { get; set; }
        public virtual DbSet<Reminder> Reminders { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<Office> Offices { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseNpgsql($"Host={dbHost};Port={dbPort};Database={dbDatabase};Username={dbUsername};Password={dbPassword}");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure one-to-one relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Client)
                .WithOne()
                .HasForeignKey<Client>(c => c.UserId)
                .IsRequired(false);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Staff)
                .WithOne()
                .HasForeignKey<Staff>(s => s.UserId)
                .IsRequired(false);

            // Configure one-to-many relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.CheckIns)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Reminders)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId);

            // Configure Event relationships
            modelBuilder.Entity<Event>()
                .HasMany(e => e.CheckIns)
                .WithOne(c => c.Event)
                .HasForeignKey(c => c.EventId);

            modelBuilder.Ignore<EventService>();
            modelBuilder.Ignore<TimeSlot>();

        }
    }
}