using Microsoft.EntityFrameworkCore;
namespace Scheduler
{
    public class RoomService
    {
        private readonly SchedulerContext _context;

        public RoomService(SchedulerContext context)
        {
            _context = context;
        }

        public Room AddRoom(Room room)
        {
            if (_context.Rooms.Any(r => r.Name == room.Name))
                throw new InvalidOperationException("Room name must be unique.");

            _context.Rooms.Add(room);
            _context.SaveChanges();
            return room;
        }

        public bool IsRoomAvailable(int roomId, DateTime start, DateTime end)
        {
            var room = _context.Rooms.Include(r => r.ReservedTimeSlots).FirstOrDefault(r => r.RoomId == roomId);
            if (room == null) throw new KeyNotFoundException("Room not found.");
            return room.IsAvailable(start, end);
        }

        public void ReserveRoom(int roomId, TimeSlot timeSlot)
        {
            var room = _context.Rooms.Include(r => r.ReservedTimeSlots).FirstOrDefault(r => r.RoomId == roomId);
            if (room == null) throw new KeyNotFoundException("Room not found.");

            if (!room.IsAvailable(timeSlot.Start, timeSlot.End))
                throw new InvalidOperationException("Room is not available during the requested timeslot.");

            room.ReserveTimeSlot(timeSlot);
            _context.SaveChanges();
        }

        public Room? GetRoomByName(string name)
        {
            return _context.Rooms
                .Include(r => r.ReservedTimeSlots)
                .FirstOrDefault(r => r.Name.ToLower() == name.ToLower());
        }
        public Room GetRequiredRoomByName(string name)
        {
            var room = GetRoomByName(name);
            if (room == null)
                throw new KeyNotFoundException($"Room with name '{name}' not found.");
            return room;
        }


    }

}