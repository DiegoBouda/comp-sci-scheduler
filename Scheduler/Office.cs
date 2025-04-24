namespace Scheduler
{
     public class Office : Room
    {
        public int OfficeId { get; set; }
        public string OccupantName { get; set; }
        public Office(int roomId, string name, string occupantName) : base(roomId, name) {
            OccupantName = occupantName;
         }
        public Office() {}
    }
}