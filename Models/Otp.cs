using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalManagement.Models
{
    public class Otp
    {
         public int id { get; set; }
    public string email { get; set; }
    public string otp { get; set; }
    public DateTime generateTime { get; set; }
   
        
    }
}