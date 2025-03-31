using System;
using System.Collections.Generic;

namespace Scheduler
{
    public interface ICheckInService
    {
        void AddCheckIn(CheckIn checkIn);
        List<CheckIn> GetCheckInsByUserId(int userId);
        List<CheckIn> GetCheckInsByEventId(int eventId);
        int GetTotalCheckInDays(int userId, DateTime month);
    }
}