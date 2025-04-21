namespace Scheduler
{
    public class Classroom : Room
    {
        public int Capacity { get; set; }
        public Classroom(int roomId, string name, int capacity) : base(roomId, name) { 
            Capacity = capacity;
        }
        public override void Reserve()
    {
        Console.WriteLine($"Classroom {Name} (Capacity: {Capacity}) has been reserved.");
    }
    }
    
}