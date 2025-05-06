using System.Collections.Generic;
using System;
namespace Scheduler
{
    public interface IResourceAvailability
        {
            List<TimeSlot> ReservedTimeSlots { get; set; }
            bool IsAvailable(DateTime start, DateTime end);
            void ReserveTimeSlot(TimeSlot slot);
        }
}


        
