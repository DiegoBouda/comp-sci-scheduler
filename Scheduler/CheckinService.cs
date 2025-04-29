namespace Scheduler
{
    public class CheckInService
    {
        private readonly SchedulerContext _context;

        public CheckInService(SchedulerContext context)
        {
            _context = context;
        }

        public void AddCheckIn(Event evt, User user)
        {
            var checkIn = new CheckIn
            {
                Event = evt,
                EventId = evt.EventId,
                User = user,
                UserId = user.UserId,
                CheckInTime = DateTime.Now
            };

            _context.CheckIns.Add(checkIn);
            _context.SaveChanges();
        }

        public void RemoveCheckIn(CheckIn checkIn)
        {
            _context.CheckIns.Remove(checkIn);
            _context.SaveChanges();
        }

        
    }

}