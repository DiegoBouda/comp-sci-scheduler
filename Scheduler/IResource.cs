using System;

namespace Scheduler
{
    public interface IResource
    {
        string Id { get; set; }
        string Name { get; set; }
        bool IsAvailable(DateTime startTime, DateTime endTime); // Check availability within time range
        void Reserve(DateTime startTime, DateTime endTime); // Reserve the resource
    }
}