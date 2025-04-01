using System;
using System.Collections.Generic;
namespace Scheduler
{
    public class Office : IResource
    {
        public string Id { get; set; }
        public string Local { get; set; }
        public List<Staff> Teachers { get; set; }
        public string Name { get; set; }
        public Office(string id, string name, List<Staff> teachers)
        {
            Id = id;
            Name = name;
            Teachers = teachers;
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

        public void AddTeacher(Staff teacher)
        {
            // VALIDATION PLEASSSE
            Teachers.Add(teacher);
        }
    }
}