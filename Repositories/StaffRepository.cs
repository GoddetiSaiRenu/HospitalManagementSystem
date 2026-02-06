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
    public class StaffRepository: IStaff
    {
        private readonly ApplicationDbContext _context; 
        public StaffRepository(ApplicationDbContext context) 
        {
            _context = context; 
        } 
        public async Task<IEnumerable<Staff>> GetAllStaffAsync() 
        { 
            return await _context.Staffs.ToListAsync(); 
        } 
         public async Task<Staff> GetStaffByUsernameAsync(string username)
        {
            return await _context.Staffs.FirstOrDefaultAsync(c => c.username == username);
        
    }
        public async Task<IEnumerable<Doctor>> GetDoctorsByDisease(string disease)
        {
            return await _context.Doctors
                .Where(d => d.specialization == disease)
                .ToListAsync();
        }

        

        public async Task<Staff> GetStaffByIdAsync(int id) 
        { 
            return await _context.Staffs.FindAsync(id); 
        } 

        public async Task<Staff> AddStaffAsync(Staff staff) 
        { 
            _context.Staffs.Add(staff); 
            await _context.SaveChangesAsync(); 
            return staff; 
        } 
       
        public async Task<Staff> UpdateStaffAsync(Staff staff) 
        { 
            _context.Entry(staff).State = EntityState.Modified; 
            await _context.SaveChangesAsync(); 
            return staff; 
        } 

        public async Task DeleteStaffAsync(int id) 
        { 
            var staff = await _context.Staffs.FindAsync(id); 
            if (staff != null) 
            { 
                _context.Staffs.Remove(staff); 
                await _context.SaveChangesAsync(); 
            } 
        } 
  
        public async Task<Staff> AuthenticateAsync(string username, string password) 
        { 
            return await _context.Staffs
                .FirstOrDefaultAsync(s => s.username == username && s.password == password); 
        } 
    } 
}