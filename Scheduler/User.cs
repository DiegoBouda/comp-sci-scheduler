using System;
using System.Collections.Generic;

namespace Scheduler
{
    public abstract class User
    {
        public int UserId { get; set; } 
        public string UserName { get; set; }
        public string Name { get; set; } 
        public string Email { get; set; } 
        public string Role { get; set; } //Client or Staff
        public DateTime DateJoined { get; set; } //When the user joined
        public List<CheckIn> CheckIns { get; set; } //ckeckin list
        private static UserService _userService = new UserService();
        public abstract void ViewEvents(); 
        public abstract void UpdateUser();

        public EventService EventService{ get; set; }
        public abstract void RegisterForEvent(Event ev);
        public List<CheckIn> GetCheckInsForMonth(DateTime month)
        {
            return CheckIns.Where(ci => ci.CheckInTime.Month == month.Month && ci.CheckInTime.Year == month.Year).ToList();
        }

        public void AddCheckIn(CheckIn checkIn)
        {
            CheckIns.Add(checkIn);
        }
        public void RemoveCheckIn(CheckIn checkIn)
        {
            CheckIns.Remove(checkIn);
        }
        public void DeleteUser()
        {
            _userService.DeleteUser(UserId);
        }

    }
}
