using System;
namespace Scheduler.Models
{
     public class Office : Room
    {
        public int OfficeId { get; set; }
        public Department Department{ get; set; }
        
        public Office() {}
        public override string Reserve()
        {
            return $"Office {Name} (Department: {Department}) reserved.";
        }

        public override string ToString()
        {
            return $"{Name} (Office, ID: {RoomId})";
        }

    }
}