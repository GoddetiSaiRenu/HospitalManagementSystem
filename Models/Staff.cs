using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class Staff
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int staffID { get; set; }

        [Required(ErrorMessage = "First Name is Required")]
        public string? firstName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        public string? lastName { get; set; }

        [Required(ErrorMessage = "Username is Required")]
        public string? username { get; set; }

        [Required(ErrorMessage = "UserType is Required")]
        public string? userType { get; set; } // e.g., Admin, Operator, etc.


        [Required(ErrorMessage = "Password is Required")]
        public string? password { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string? email { get; set; }

        [Required(ErrorMessage = "Phone Number is Required")]
        public string? phoneNumber { get; set; }

       

     
    }
}


    