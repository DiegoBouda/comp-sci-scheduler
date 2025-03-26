public class Room : IRessource
{
    public string Id { get; set; }
    public string Name { get; set; }
    
    public Room(string id, string name)
    {
        Id = id;
        Name = name;
    }

    public bool IsAvailable(DateTime startTime, DateTime endTime)
    {
        //logic to check if the room is available during the time range
        return true;
    }

    public void Reserve(DateTime startTime, DateTime endTime)
    {
        //logic to reserve the room
    }
}