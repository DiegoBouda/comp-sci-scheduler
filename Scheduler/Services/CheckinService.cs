using System;
using Scheduler.Models;
using Scheduler.Data;
namespace Scheduler.Services
{
    public class CheckInService
    {
        public CheckInService(){}

        public static void AddCheckIn(Event evt, User user, SchedulerContext context)
        {
            var checkIn = new CheckIn
            {
                Event = evt,
                EventId = evt.EventId,
                User = user,
                UserId = user.UserId,
                CheckInTime = DateTime.Now
            };

            context.CheckIns.Add(checkIn);
            context.SaveChanges();
        }

        public static void RemoveCheckIn(CheckIn checkIn, SchedulerContext context)
        {
            context.CheckIns.Remove(checkIn);
            context.SaveChanges();
        }

        
    }

}