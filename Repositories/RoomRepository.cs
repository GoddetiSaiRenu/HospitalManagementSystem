using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Data;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Repositories
{
    public class RoomRepository: IRoom
    {

        private readonly ApplicationDbContext _context;
 
        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

    
        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await _context.Rooms.ToListAsync();
        }

        public async Task<Room> GetRoomByIdAsync(int id)
        {
            return await _context.Rooms.FindAsync(id);
        }

        public async Task AddRoomAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRoomAsync(Room room)
        {
            _context.Entry(room).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRoomAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> RoomExistsAsync(int id)
        {
            return await _context.Rooms.AnyAsync(r => r.RoomID == id);
        }
        public Task<decimal> GetRoomRateAsync(string roomType)
        {
            // Retrieve the room rate based on the room type
            return Task.FromResult(roomType switch
            {
                "GeneralWard" => Room.GeneralWardRoomRate,
                "Private" => Room.PrivateRoomRate,
                "ICU" => Room.IcuRoomRate,
                "StepDown" => Room.StepDownRoomRate,
                "Isolation" => Room.IsolationRoomRate,
                "Specialized" => Room.SpecializedRoomRate,
                _ => 0 // Handle unknown room types
            });
        }
    }
}
