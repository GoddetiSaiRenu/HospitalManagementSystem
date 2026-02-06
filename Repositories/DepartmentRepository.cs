using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models; 
using Microsoft.EntityFrameworkCore; 
using HospitalManagement.Data; 
using HospitalManagement.Interfaces; 

namespace HospitalManagement.Repositories
{
    public class DepartmentRepository: IDepartment 
    { 
        private readonly ApplicationDbContext _context; 
        public DepartmentRepository(ApplicationDbContext context) 
        { 
            _context = context; 
        } 
        public async Task<IEnumerable<Department>> GetAllAsync() 
        { 
            return await _context.Departments.ToListAsync(); 
        } 
        public async Task<Department> GetByIdAsync(int id) 
        { 
            return await _context.Departments.FindAsync(id); 
        } 

        public async Task AddAsync(Department department) 
        { 
            await _context.Departments.AddAsync(department); 
            await _context.SaveChangesAsync(); 
        } 

        public async Task UpdateAsync(Department department) 
        { 
            _context.Departments.Update(department); 

            await _context.SaveChangesAsync(); 
        } 

        public async Task DeleteAsync(int id) 
        { 

            var department = await _context.Departments.FindAsync(id); 
            if (department != null) 
            { 
                _context.Departments.Remove(department); 
                await _context.SaveChangesAsync(); 

            } 
        } 

         public async Task<IEnumerable<Doctor>> GetDoctorsByDepartmentAsync(int departmentID)
        {
            return await _context.Doctors.Where(d => d.departmentID == departmentID).ToListAsync();
        }
    } 
}