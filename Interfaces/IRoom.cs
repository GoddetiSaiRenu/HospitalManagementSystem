using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models;


namespace HospitalManagement.Interfaces
{
    public interface IRoom
    {
        Task<IEnumerable<Room>> GetAllRoomsAsync();
    Task<Room> GetRoomByIdAsync(int id);
    Task AddRoomAsync(Room room);
    Task UpdateRoomAsync(Room room);
    Task DeleteRoomAsync(int id);
    Task<bool> RoomExistsAsync(int id);
    Task<decimal> GetRoomRateAsync(string roomType);    
    }
}