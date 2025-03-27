public class Event
{
    public int EventId { get; set; } 
    public string Title { get; set; } 
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Location { get; set; }
    public string Category { get; set; }
    public List<Reminder> Reminders { get; set; } //list of reminders associated with this event
    public List<CheckIn> CheckIns { get; set; } // List checkins for this event
    public List<IResource> Resources { get; set;}

    public Event(string title, DateTime startTime, DateTime endTime, string location, string category, List<Reminder> reminders, List<CheckIn> checkIns, List<IResources> resources)
    {
        Title = title;
        StartTime = startTime;
        EndTime = endTime;
        Location = location;
        Category = category;
        Reminders = reminders;
        CheckIns = checkIns;
        Resources = resources;
        
    }
    
    // Methods
    public void AddReminder(Reminder reminder) 
    {
        Reminders.Add(reminder)
    }
    public void RemoveReminder(Reminder reminder) 
    { 
        Reminders.Remove(reminder)
    }
    public void AddCheckIn(CheckIn checkIn) 
    {
        CheckIns.Add(checkIn)
    }
    public void RemoveCheckIn(CheckIn checkIn) 
    {
        CheckIns.Remove(checkIn)
    }
    public List<Reminder> GetReminders() 
    { 
        return Reminders
    }
    public List<CheckIn> GetCheckIns() 
    { 
        return CheckIns
    }
}
