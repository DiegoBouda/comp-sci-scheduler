public class Staff : User
{
    public string Department { get; set; }
    public List<Event> ManagedEvents { get; set; } // List of events that the staff is managing

    public Staff(int userId, string name, string email, DateTime dateJoined, string department)
    {
        UserId = userId;
        Name = name;
        Email = email;
        DateJoined = dateJoined;
        Role = "Staff";
        Department = department;
        ManagedEvents = new List<Event>();
        CheckIns = new List<CheckIn>();
    }


    public override void ViewEvents()
    {
        //Show all events managed by staff, could be specific to department
    }

    // different privileges from clients
    public override void RegisterForEvent(Event ev)
    {
        
    }

    // create, update, delete events
    public void ManageEvent(Event ev, string action)
    {
       
    }
}
