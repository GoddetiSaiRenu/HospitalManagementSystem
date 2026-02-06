using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using HospitalManagement.Models;
using HospitalManagement.Repositories;
using HospitalManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;


namespace HospitalManagement.Controllers
{
    [Route("api/[controller]")]
  //  [Authorize(Roles = "Customer")]
    [ApiController]
    public class ChangePasswordController : Controller
    {
        private readonly IDoctor _doctorRepository;
        private readonly IStaff _staffRepository;
 
        public ChangePasswordController(IDoctor doctorRepository, IStaff staffRepository)
        {
            _doctorRepository = doctorRepository;
            _staffRepository = staffRepository;
          //  _forgotPasswordRepository = forgotRepository;
        }
 
        [HttpPut("Doctor")]
         [Authorize(Roles = "Doctor")]

        public async Task<IActionResult> ChangePasswordDoctor([FromBody] ChangePassword model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
 
            // Get the customer by username (or email)
            var customer = await _doctorRepository.GetDoctorByUsernameAsync(model.username);
 
            if (customer == null)
            {
                return NotFound("Customer not found");
            }
 
            // Verify the current password
            if (!VerifyPasswordDoctor(customer, model.currentPassword))
            {
                return BadRequest("Invalid current password");
            }
 
            // Update the password in the database
            customer.password = model.newPassword;
            await _doctorRepository.UpdateDoctorAsync(customer);

         //   PasswordDoctorResetSuccessfulByEmail(customer.email);
 
           
 
 
            return Ok(new{message="Password changed successfully."});
        }
 
        private bool VerifyPasswordDoctor(Doctor doctor, string currentPassword)
        {
            // Perform password verification logic here
            // This could involve comparing hashed passwords
            return doctor.password == currentPassword; // For demonstration purposes, plain comparison
        }
       /* private void PasswordDoctorResetSuccessfulByEmail(string recipientEmail)
    {
        _forgotPasswordRepository.SendEmailAsync(recipientEmail, "Password Changed Successfully", "Your password has been changed successfully.");
    }
*/

         [HttpPut("Staff")]
          [Authorize(Roles = "Staff")]

        public async Task<IActionResult> ChangePasswordStaff([FromBody] ChangePassword model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
 
            // Get the customer by username (or email)
            var customer = await _staffRepository.GetStaffByUsernameAsync(model.username);
 
            if (customer == null)
            {
                return NotFound("Customer not found");
            }
 
            // Verify the current password
            if (!VerifyPasswordStaff(customer, model.currentPassword))
            {
                return BadRequest("Invalid current password");
            }
 
            // Update the password in the database
            customer.password = model.newPassword;
            await _staffRepository.UpdateStaffAsync(customer);

           //  PasswordStaffResetSuccessfulByEmail(customer.email);
 
 
            return Ok(new{message="Password changed successfully."});
        }
      /*   private void PasswordStaffResetSuccessfulByEmail(string recipientEmail)
    {
        _forgotPasswordRepository.SendEmailAsync(recipientEmail, "Password Changed Successfully", "Your password has been changed successfully.");
    }*/
 
        private bool VerifyPasswordStaff(Staff staff, string currentPassword)
        {
            // Perform password verification logic here
            // This could involve comparing hashed passwords
            return staff.password == currentPassword; // For demonstration purposes, plain comparison
        }
    

    

       }
}