using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models; 



namespace HospitalManagement.Interfaces
{
    public interface IStaff
    {
        

        Task<IEnumerable<Staff>> GetAllStaffAsync(); 
        Task<Staff> GetStaffByIdAsync(int id); 
        Task<Staff> AddStaffAsync(Staff staff); 
        Task<Staff> UpdateStaffAsync(Staff staff); 
        Task DeleteStaffAsync(int id); 
        Task<Staff> AuthenticateAsync(string username, string password); 
        
         Task<Staff> GetStaffByUsernameAsync(string username);
        Task<IEnumerable<Doctor>> GetDoctorsByDisease(string disease);
        

    } 

} 

 
