using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalManagement.Models
{
    public class ResetPasswordRequest
    {
        public string? email { get; set; }
        public string? otp { get; set; } // Assuming OTP is an integer
    public string? newPassword { get; set; }
    public string? confirmPassword { get; set; }

        
    }
}