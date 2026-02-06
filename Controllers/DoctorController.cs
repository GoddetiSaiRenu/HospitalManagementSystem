using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : Controller
    {
        private readonly IDoctor _doctorRepository;

        public DoctorController(IDoctor doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Staff")]
        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            return await _doctorRepository.GetAllDoctorsAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Staff, Doctor")]
        public async Task<ActionResult<Doctor>> GetDoctorByIdAsync(int id)
        {
            var doctor = await _doctorRepository.GetDoctorByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return doctor;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Doctor>> AddDoctorAsync(Doctor doctor)
        {
            var res = await _doctorRepository.AddDoctorAsync(doctor);
            return Ok(res);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<IActionResult> UpdateDoctorAsync(int id, Doctor doctor)
        {
            if (id != doctor.doctorID)
            {
                return BadRequest("Doctor ID in the URL does not match the ID in the request body.");
            }

            var result = await _doctorRepository.UpdateDoctorAsync(doctor);
            if (result)
            {
                return Ok(new { message = "Doctor updated successfully." });
            }
            else
            {
                return StatusCode(500, new { error = "Failed to update doctor." });
            }
        }

         [HttpGet("{doctorId}/patients")]
         
        [Authorize(Roles = "Admin, Staff, Doctor")]
        public async Task<ActionResult<IEnumerable<Patient>>> GetAssignedPatients(int doctorId)
        {
            var assignedPatients = await _doctorRepository.GetAssignedPatients(doctorId);
            if (assignedPatients == null)
            {
                return NotFound();
            }
            return Ok(assignedPatients);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDoctorAsync(int id)
        {
            var deleted = await _doctorRepository.DeleteDoctorAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return Ok(new { message = "Deleted successfully." });
        }
    }


  
}