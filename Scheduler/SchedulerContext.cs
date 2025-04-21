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
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Location)
                .WithOne(r => r.Event)
                .HasForeignKey<Event>(e => e.RoomId); // Event has the FK

            modelBuilder.Ignore<EventService>();
            modelBuilder.Ignore<TimeSlot>();
        }
    }
}