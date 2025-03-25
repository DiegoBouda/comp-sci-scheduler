public class Client : User
{

    public string PreferredEventCategory { get; set; } 

    public Client(int userId, string name, string email, DateTime dateJoined, string preferredEventCategory)
    {
        UserId = userId;
        Name = name;
        Email = email;
        DateJoined = dateJoined;
        Role = "Client";
        PreferredEventCategory = preferredEventCategory;
        CheckIns = new List<CheckIn>();
    }

    public override void ViewEvents()
    {
        //Show events, could befiltered by preferred category
    }

    public override void RegisterForEvent(Event ev)
    {

    }

    // Additional client-specific method: Check if client is eligible for VIP events
    public bool IsEligibleForEvents()
    {
        return true;
    }
}
