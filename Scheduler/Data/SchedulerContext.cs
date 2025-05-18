using Microsoft.EntityFrameworkCore;
using Scheduler.Models;
using Scheduler.Services;
using Microsoft.EntityFrameworkCore.Design;
using System;

namespace Scheduler.Data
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
        public virtual DbSet<Staff> Staffs { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<CheckIn> CheckIns { get; set; }
        public virtual DbSet<Reminder> Reminders { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<Office> Offices { get; set; }
        public virtual DbSet<Classroom> Classrooms { get; set; }

        public virtual DbSet<TimeSlot> TimeSlots { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            optionsBuilder.UseNpgsql($"Host={dbHost};Port={dbPort};Database={dbDatabase};Username={dbUsername};Password={dbPassword}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("Role")
                .HasValue<Client>("Client")
                .HasValue<Staff>("Staff");
            
            modelBuilder.Entity<Staff>()
                .HasMany(s => s.ManagedEvents)
                .WithOne(e => e.Organizer)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<Room>()
                .HasDiscriminator<string>("RoomType")
                .HasValue<Classroom>("Classroom")
                .HasValue<Office>("Office");
            modelBuilder.Entity<Room>()
                .HasIndex(r => r.Name)
                .IsUnique();


            modelBuilder.Entity<Event>()
                .HasOne(e => e.Room)
                .WithMany(r => r.Events)
                .HasForeignKey(e => e.RoomId);

            modelBuilder.Entity<CheckIn>()
                .HasOne(ci => ci.Event)
                .WithMany(e => e.CheckIns)
                .HasForeignKey(ci => ci.EventId);

            modelBuilder.Entity<CheckIn>()
                .HasOne(ci => ci.User)
                .WithMany(u => u.CheckIns)
                .HasForeignKey(ci => ci.UserId);

  
            modelBuilder.Entity<Reminder>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reminders)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Reminder>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Reminders)
                .HasForeignKey(r => r.EventId);

            modelBuilder.Entity<TimeSlot>(entity =>
            {
                entity.HasOne(ts => ts.Room)
                    .WithMany(r => r.ReservedTimeSlots)
                    .HasForeignKey(ts => ts.RoomId)
                    .OnDelete(DeleteBehavior.Cascade); 

                entity.HasOne(ts => ts.User)
                    .WithMany(u => u.ReservedTimeSlots)
                    .HasForeignKey(ts => ts.UserId)
                    .OnDelete(DeleteBehavior.Cascade); 
            });

            modelBuilder.Ignore<EventService>();
            modelBuilder.Ignore<UserService>();
            modelBuilder.Ignore<RoomService>();
            modelBuilder.Ignore<CheckInService>();
            modelBuilder.Ignore<ReminderService>();
            modelBuilder.Ignore<NotificationService>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
