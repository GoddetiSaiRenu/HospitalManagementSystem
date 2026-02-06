using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 using System.Collections.Generic; 
using System.Threading.Tasks; 
using HospitalManagement.Models; 

namespace HospitalManagement.Interfaces
{
    public interface IDepartment
    {

        Task<IEnumerable<Department>> GetAllAsync(); 

        Task<Department> GetByIdAsync(int id); 

        Task AddAsync(Department department); 

        Task UpdateAsync(Department department); 

        Task DeleteAsync(int id); 
        Task<IEnumerable<Doctor>> GetDoctorsByDepartmentAsync(int departmentID);


    } 

} 
