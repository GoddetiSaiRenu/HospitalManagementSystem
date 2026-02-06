using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HospitalManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatient _patientRepository;

        public PatientController(IPatient patientRepository)
        {
            _patientRepository = patientRepository;
        }

        // GET: api/Patients
        [HttpGet]
        
        [Authorize(Roles = "Admin, Staff, Doctor")]
        public async Task<ActionResult<IEnumerable<Patient>>> GetPatients()
        {
            return Ok(await _patientRepository.GetAllPatientsAsync());
        }

        // GET: api/Patients/5
        [HttpGet("{id}")]
        
        [Authorize(Roles = "Admin, Staff, Doctor")]
        public async Task<ActionResult<Patient>> GetPatient(int id)
        {
            var patient = await _patientRepository.GetPatientByIdAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            return Ok(patient);
        }

        // PUT: api/Patients/5
       // PatientsController

[HttpPut("{id}")]

[Authorize(Roles = "Admin, Staff")]
public async Task<IActionResult> UpdatePatientAsync(int id, Patient patient)
{
    if (id != patient.PatientID)
    {
        return NotFound(new { message = "Patient id not match" });
    }

    var updated = await _patientRepository.UpdatePatientAsync(patient);
    if (!updated)
    {
        return NotFound("Patient not found.");
    }

    return Ok(new { Message = "patient updated successfully." });
}

[HttpPost]

[Authorize(Roles = "Admin, Staff")]
public async Task<ActionResult<Patient>> PostPatient(Patient patient)
{
    if (patient.PatientID != 0) // Ensure patient ID is not set
    {
        ModelState.AddModelError("PatientID", "Patient ID should not be set.");
        return BadRequest(ModelState);
    }

    await _patientRepository.AddPatientAsync(patient);
    return CreatedAtAction(nameof(GetPatient), new { id = patient.PatientID }, patient);
}


        // DELETE: api/Patients/5
        [HttpDelete("{id}")]
        
        [Authorize(Roles = "Admin, Staff")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            if (!await _patientRepository.PatientExistsAsync(id))
            {
                return NotFound(new { message = "Patient not found" });
            }

            await _patientRepository.DeletePatientAsync(id);
            return Ok(new { message = "Patient deleted successfully" });
        }

         [HttpGet("ByDoctorId/{doctorId}")]
         
        [Authorize(Roles = "Admin, Staff, Doctor")]
        public async Task<ActionResult<IEnumerable<Patient>>> GetPatientsByDoctorId(int doctorId)
        {
            var patients = await _patientRepository.GetAllPatientsAsync();
            var patientsByDoctorId = patients.Where(p => p.DoctorID == doctorId).ToList();
 
            if (!patientsByDoctorId.Any())
            {
                return NotFound();
            }
 
            return Ok(patientsByDoctorId);
        }
    }
}
