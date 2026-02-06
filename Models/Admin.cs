using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalManagement.Models
{
    public class Admin
    {
         [Key]
         [Required(ErrorMessage = "Admin ID is required.")]
       public int adminID {get; set;}

        [Required(ErrorMessage = "Username is required.")]
      //  [MinLength(6, ErrorMessage = "Username must be at least 6 characters long.")]
       public string? username {get; set;}

        [Required(ErrorMessage = "Password is required.")]
       // [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
      //  [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]+$", 
       //     ErrorMessage = "Password must contain at least one letter, one numeric digit, and one special character.")]
        public string? password {get; set;}


        [Required(ErrorMessage = "User type is required.")]
      
        public string? userType {get; set;}
      
       
       
         
    }
}