using System;
namespace Scheduler.Models
{
    public class Classroom : Room
    {
        public int Capacity { get; set; }
        public string Subject { get; set; } = string.Empty;
        public override void Reserve()
        {
            Console.WriteLine($"Classroom {Name} (Capacity: {Capacity}) has been reserved.");
        }
        public override string ToString()
        {
            return $"{Name} (Classroom, Capacity: {Capacity}, ID: {RoomId})";
        }

    }
    
}