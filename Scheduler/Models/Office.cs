using System;
namespace Scheduler.Models
{
     public class Office : Room
    {
        public int OfficeId { get; set; }
        public string OccupantName { get; set; }
        
        public Office() {}
        public override void Reserve()
        {
            Console.WriteLine($"Office {Name} reserved for {OccupantName}.");
        }

        public override string ToString()
        {
            return $"{Name} (Office, ID: {RoomId})";
        }

    }
}