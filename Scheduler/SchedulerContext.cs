using Microsoft.EntityFrameworkCore;

namespace Scheduler
{
    public class SchedulerContext : DbContext
    {
        public SchedulerContext(DbContextOptions<SchedulerContext> options) : base(options)
        {
        }
        public SchedulerContext(): base()
        {
        }
        
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Account> Accounts { get; set; }
        public virtual DbSet<Staff> Staffs { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<CheckIn> CheckIns { get; set; }
        public virtual DbSet<Reminder> Reminders { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<Office> Offices { get; set; }
        public virtual DbSet<Classroom> Classrooms { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=scheduler.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("Role")
                .HasValue<Client>("Client")
                .HasValue<Staff>("Staff");

            modelBuilder.Entity<Room>()
                .HasDiscriminator<string>("RoomType")
                .HasValue<Classroom>("Classroom")
                .HasValue<Office>("Office");

            // User -> Account(1-to-1)
            modelBuilder.Entity<User>()
                .HasOne<Account>()
                .WithOne(a => a.User)
                .HasForeignKey<User>(u => u.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // Event -> Room (1-1)
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Location)
                .WithMany(r => r.Events)
                .HasForeignKey(e => e.RoomId);

            // CheckIn -> Event (many-1)
            modelBuilder.Entity<CheckIn>()
                .HasOne(ci => ci.Event)
                .WithMany(e => e.CheckIns)
                .HasForeignKey(ci => ci.EventId);

            // CheckIn -> User(many-to-1)
            modelBuilder.Entity<CheckIn>()
                .HasOne(ci => ci.User)
                .WithMany(u => u.CheckIns)
                .HasForeignKey(ci => ci.UserId);

            // Reminder -> User
            modelBuilder.Entity<Reminder>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reminders)
                .HasForeignKey(r => r.UserId);

            // Reminder -> Event
            modelBuilder.Entity<Reminder>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Reminders);

            // Room optional current event
            modelBuilder.Entity<Room>()
                .HasOne(r => r.Event)
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Ignore<EventService>();
            modelBuilder.Ignore<TimeSlot>();
            modelBuilder.Ignore<UserService>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
