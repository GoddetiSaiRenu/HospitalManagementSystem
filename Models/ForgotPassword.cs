using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class ForgotPassword
    {
         [Required]
        [EmailAddress]
        public string email { get; set; }
       
        
    }
}