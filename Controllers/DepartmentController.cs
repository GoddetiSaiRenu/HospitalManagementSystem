using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
 using HospitalManagement.Interfaces; 
using HospitalManagement.Models; 
using HospitalManagement.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    [Route("api/[controller]")] 
    [ApiController] 
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartment _departmentRepository; 
        public DepartmentController(IDepartment departmentRepository) 
        { 
            _departmentRepository = departmentRepository; 
        } 

        [HttpGet] 
        [Authorize(Roles = "Admin, Staff")]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments() 
        { 
            var departments = await _departmentRepository.GetAllAsync(); 
            return Ok(departments); 
        } 
 
        [HttpGet("{id}")] 
        [Authorize(Roles = "Admin, Staff")]
        public async Task<ActionResult<Department>> GetDepartment(int id) 
        { 
            var department = await _departmentRepository.GetByIdAsync(id); 
            if (department == null) 
            { 
                return NotFound(); 
            } 
            return Ok(department); 

        } 

 
        [HttpPost]
        [Authorize(Roles = "Admin")] 
        
        public async Task<ActionResult<Department>> PostDepartment(Department department) 
        { 
            await _departmentRepository.AddAsync(department); 
            return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentID }, department); 

        } 

       [HttpPut("{id}")] 
       [Authorize(Roles = "Admin")]
       public async Task<IActionResult> PutDepartment(int id, Department department) 
       { 
        if (id != department.DepartmentID) 
        { 
            return BadRequest(); 
        } 
        await _departmentRepository.UpdateAsync(department); 
        return Ok(new { Message = "Department updated successfully." }); 
        } 
        
        [HttpDelete("{id}")] 
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteDepartment(int id) 
        { 
            await _departmentRepository.DeleteAsync(id); 
            return Ok(new { Message = "Department deleted successfully." }); 
        } 

        [HttpGet("department/{departmentID}")]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetDoctorsByDepartment(int departmentID)
        {
            var doctors = await _departmentRepository.GetDoctorsByDepartmentAsync(departmentID);

            if (doctors == null || !doctors.Any())
            {
                return NotFound();
            }

            return Ok(doctors);
        }
        } 

} 
       /* private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(ILogger<DepartmentController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }*/
