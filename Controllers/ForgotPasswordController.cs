using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using HospitalManagement.Repositories;
using HospitalManagement.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using HospitalManagement.Models;
using System.Text;

namespace HospitalManagement.Controllers
{
   [Route("api/[controller]")]
    [ApiController]
    public class ForgotPasswordController : Controller
    {
         private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
         private readonly ForgotPasswordRepository _forgotPasswordRepository;
        public ForgotPasswordController(IConfiguration configuration, ApplicationDbContext dbContext, ForgotPasswordRepository forgotPasswordRepository)
        {
            _configuration = configuration;
            _context = dbContext;
         //   _customerRepository = customerRepository;
            _forgotPasswordRepository = forgotPasswordRepository;
        }
 
        [HttpPost("ForgotPasswordDoctor")]
        public async Task<IActionResult> ForgotPasswordDoctor(ForgotPassword p )
        {
            var customer = await _context.Doctors.FirstOrDefaultAsync(c => c.email == p.email);
            if (customer == null)
            {
                return NotFound(new{message = "Doctor not found."});
            }

            var otpRecord = await _context.Otps.FirstOrDefaultAsync(o => o.email == p.email);
    if (otpRecord == null)
    {
        otpRecord = new Otp { email = p.email };
        _context.Otps.Add(otpRecord);
    }
 
            // Generate OTP
            var otp = GenerateOTP();
 
            // Store OTP in the database
            otpRecord.otp = otp;
            otpRecord.generateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
 
            // Send OTP to the customer's email
            SendOTPByDoctorEmail(customer.email, otp);
 
            return Ok(new { message = "OTP sent successfully."});
        }
 
        private string GenerateOTP()
        {
            // Generate a random 6-digit OTP
            var otp = new StringBuilder();
            var random = new Random();
            for (int i = 0; i < 6; i++)
            {
                otp.Append(random.Next(0, 9));
            }
            return otp.ToString();
        }
 
        private void SendOTPByDoctorEmail(string recipientEmail, string otp)
        {
            _forgotPasswordRepository.SendEmailAsync(recipientEmail, "OTP for password reset", $"Your otp is {otp}");
        }
 
        [HttpPost("ResetDoctorPasswordWithOTP")]
        public async Task<IActionResult> ResetDoctorPasswordWithOTP(ResetPasswordRequest r)
        {
             var otpRecord = await _context.Otps.FirstOrDefaultAsync(o => o.email == r.email && o.otp == r.otp);
    if (otpRecord == null)
    {
        return BadRequest(new { error = "Invalid OTP or email." });
    }

    if (DateTime.UtcNow.Subtract(otpRecord.generateTime).TotalMinutes > 10)
    {
        return BadRequest("OTP has expired.");
    }

            var customer = await _context.Doctors.FirstOrDefaultAsync(c => c.email == r.email);
            if (customer == null)
            {
              return BadRequest(new { error = "Invalid OTP or email./Customer Not found" });
            }
 
         
 
            customer.password = r.newPassword; 
               await _context.SaveChangesAsync();
            PasswordResetSuccessfulByEmail(r.email);
 
            return Ok(new{message = "Password reset successful."});
        }
 
     
         private void PasswordResetSuccessfulByEmail(string recipientEmail)
    {
        _forgotPasswordRepository.SendEmailAsync(recipientEmail, "Password Changed Successfully", "Your password has been changed successfully.");
    }

      [HttpPost("ForgotPasswordStaff")]
        public async Task<IActionResult> ForgotPasswordStaff(ForgotPassword p )
        {
            var customer = await _context.Staffs.FirstOrDefaultAsync(c => c.email == p.email);
            if (customer == null)
            {
                return NotFound(new{message = "Staff not found."});
            }

            var otpRecord = await _context.Otps.FirstOrDefaultAsync(o => o.email == p.email);
    if (otpRecord == null)
    {
        otpRecord = new Otp { email = p.email };
        _context.Otps.Add(otpRecord);
    }
 
            // Generate OTP
            var otp = GenerateOTP();
 
            // Store OTP in the database
            otpRecord.otp = otp;
            otpRecord.generateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
 
            // Send OTP to the customer's email
            SendOTPByEmail(customer.email, otp);
 
            return Ok(new { message = "OTP sent successfully."});
        }
 
        private void SendOTPByEmail(string recipientEmail, string otp)
        {
            _forgotPasswordRepository.SendEmailAsync(recipientEmail, "OTP for password reset", $"Your otp is {otp}");
        }
 
        [HttpPost("ResetStaffPasswordWithOTP")]
        public async Task<IActionResult> ResetStaffPasswordWithOTP(ResetPasswordRequest r)
        {
             var otpRecord = await _context.Otps.FirstOrDefaultAsync(o => o.email == r.email && o.otp == r.otp);
    if (otpRecord == null)
    {
        return BadRequest(new { error = "Invalid OTP or email." });
    }

    if (DateTime.UtcNow.Subtract(otpRecord.generateTime).TotalMinutes > 10)
    {
        return BadRequest("OTP has expired.");
    }

            var customer = await _context.Staffs.FirstOrDefaultAsync(c => c.email == r.email);
            if (customer == null)
            {
              return BadRequest(new { error = "Invalid OTP or email./Staff Not found" });
            }
 
         
 
            customer.password = r.newPassword; 
               await _context.SaveChangesAsync();
            PasswordResetSuccessfulByEmail(r.email);
 
            return Ok(new{message = "Password reset successful."});
        }
 
     
 
    }
}
