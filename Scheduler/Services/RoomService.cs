using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Data;
using Scheduler.Models;
namespace Scheduler.Services
{
    public class RoomService
    {
        public RoomService(){}

        public static Room AddRoom(Room room, SchedulerContext context)
        {
            if (context.Rooms.Any(r => r.Name == room.Name))
                throw new InvalidOperationException("Room name must be unique.");

            context.Rooms.Add(room);
            context.SaveChanges();
            return room;
        }

        public static bool IsRoomAvailable(int roomId, DateTime start, DateTime end, SchedulerContext context)
        {
            var room = context.Rooms.Include(r => r.ReservedTimeSlots).FirstOrDefault(r => r.RoomId == roomId);
            if (room == null) throw new KeyNotFoundException("Room not found.");
            return room.IsAvailable(start, end);
        }

        public static void ReserveRoom(int roomId, TimeSlot timeSlot, SchedulerContext context)
        {
            var room = context.Rooms.Include(r => r.ReservedTimeSlots).FirstOrDefault(r => r.RoomId == roomId);
            if (room == null) throw new KeyNotFoundException("Room not found.");

            if (!room.IsAvailable(timeSlot.Start, timeSlot.End))
                throw new InvalidOperationException("Room is not available during the requested timeslot.");

            room.ReserveTimeSlot(timeSlot);
            context.SaveChanges();
        }

        public static Room? GetRoomByName(string name, SchedulerContext context)
        {
            return context.Rooms
                .Include(r => r.ReservedTimeSlots)
                .FirstOrDefault(r => r.Name.ToLower() == name.ToLower());
        }
        public static Room GetRequiredRoomByName(string name, SchedulerContext context)
        {
            var room = GetRoomByName(name,context);
            if (room == null)
                throw new KeyNotFoundException($"Room with name '{name}' not found.");
            return room;
        }
        public static List<Room> GetAllRooms(SchedulerContext context)
        {
            return context.Rooms.ToList();
        }


    }

}