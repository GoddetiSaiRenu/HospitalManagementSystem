using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models;

namespace HospitalManagement.Interfaces
{
    public interface ISchedule
    {
         Task<List<Schedule>> GetAllSchedulesAsync();
        Task<Schedule> GetScheduleByIdAsync(int id);
        Task<IEnumerable<Schedule>> GetSchedulesByDoctorId(int doctorId);
     
        Task CreateScheduleAsync(Schedule schedule);
        Task UpdateScheduleAsync(Schedule schedule);
        Task DeleteScheduleAsync(Schedule schedule);
        Task<bool> ScheduleExistsAsync(int id);
        
    }
}