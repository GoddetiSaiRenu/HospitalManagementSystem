using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using HospitalManagement.Data; 
using HospitalManagement.Models; 
using Microsoft.EntityFrameworkCore;  
using Microsoft.IdentityModel.Tokens; 
using System.IdentityModel.Tokens.Jwt; 
using System.Security.Claims; 
using System.Text;
using HospitalManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;


namespace HospitalManagement.Controllers
{
    [Route("api/[controller]")] 

    [ApiController] 
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context; 
        private readonly IConfiguration _configuration; 
        private readonly IStaff _staffRepository;
        public StaffController(ApplicationDbContext context, IConfiguration configuration, IStaff staffRepository) 
        { 
            _context = context; 
            _configuration = configuration; 
            _staffRepository = staffRepository;

        } 

        [HttpGet] 
       
        [Authorize(Roles = "Admin, Staff")] 
        public async Task<ActionResult<IEnumerable<Staff>>> GetStaff() 
        { 
            return await _context.Staffs.ToListAsync(); 
        } 


        [HttpGet("{id}")] 
       
        [Authorize(Roles = "Admin, Staff")]
        public async Task<ActionResult<Staff>> GetStaff(int id) 
        { 
            var staff = await _context.Staffs.FindAsync(id); 
            if (staff == null) 
            { 
                return NotFound(); 
            } 
            return staff; 
        } 

        [HttpPost] 
        
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Staff>> CreateStaff(Staff staff) 
        { 
            if (!ModelState.IsValid) 
            { 
                return BadRequest(ModelState); 
            } 
            _context.Staffs.Add(staff); 
            await _context.SaveChangesAsync(); 
            return CreatedAtAction(nameof(GetStaff), new { id = staff.staffID }, staff); 

        } 

        [HttpPut("{id}")] 
        
        [Authorize(Roles = "Admin, Staff")]
        public async Task<IActionResult> UpdateStaff(int id, Staff staff) 
        { 
            if (id != staff.staffID) 
            { 
                return BadRequest(); 
            } 

            _context.Entry(staff).State = EntityState.Modified; 
            try 
            { 
                await _context.SaveChangesAsync(); 
            } 
            catch (DbUpdateConcurrencyException) 
            { 
                if (!StaffExists(id)) 
                { 
                    return NotFound(); 
                } 
                else 
                { 
                    throw; 
                } 
            } 
            return NoContent(); 
        } 

         [HttpGet("doctors-by-disease/{disease}")]
         
        [Authorize(Roles = "Admin, Staff")]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetDoctorsByDisease(string disease)
        {
            var doctors = await _staffRepository.GetDoctorsByDisease(disease);
            if (!doctors.Any())
            {
                return NotFound("No doctors found for the specified disease.");
            }
            return Ok(doctors);
        }

        [HttpDelete("{id}")] 
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> DeleteStaff(int id) 
        { 
            var staff = await _context.Staffs.FindAsync(id); 

            if (staff == null) 
            { 
                return NotFound(); 
            } 
            _context.Staffs.Remove(staff); 
            await _context.SaveChangesAsync(); 
            return NoContent(); 
        } 

        private bool StaffExists(int id) 
        { 
            return _context.Staffs.Any(e => e.staffID == id); 
        }
    } 

} 
     