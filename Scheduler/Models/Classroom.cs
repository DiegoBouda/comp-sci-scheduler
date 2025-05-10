namespace Scheduler.Models
{
    public class Classroom : Room
    {
        public bool IsLab { get; set; }
        public override string Reserve()
        {
            return ToString() + " reserved!";
        }
        public override string ToString()
        {
            string roomType = IsLab ? "Lab: " : "Classroom: ";
            return roomType + $"{Name} (Capacity: {Capacity}, ID: {RoomId}).";
        }

    }
    
}