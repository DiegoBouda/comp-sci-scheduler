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
    public List<IRessource> Ressources { get; set;}

    public Event(string title, DateTime startTime, DateTime endTime, string location, string category, List<Reminder> reminders, List<CheckIn> checkIns, List<IRessources> ressources)
    {
        Title = title;
        StartTime = startTime;
        EndTime = endTime;
        Location = location;
        Category = category;
        Reminders = reminders;
        CheckIns = checkIns;
        Ressources = ressources;
        
    }
    // Methods
    public void AddReminder(Reminder reminder) 
    { /* adds a reminder to the event*/ }
    public void RemoveReminder(Reminder reminder) 
    { /*removes a reminder*/ }
    public void AddCheckIn(CheckIn checkIn) 
    { /* Adds a checkin to the event */ }
    public void RemoveCheckIn(CheckIn checkIn) 
    { /* Removes a checkin from the event */ }
    public List<Reminder> GetReminders() 
    { /*returns reminder list*/ }
    public List<CheckIn> GetCheckIns() 
    { /* return checkin list*/ }
}
