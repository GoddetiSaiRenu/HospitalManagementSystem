using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class Doctor
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int doctorID { get; set; }
 
        [Required(ErrorMessage = "First Name is Required")]
        public string? firstName { get; set; }
 
        [Required(ErrorMessage = "Last Name is Required")]
        public string? lastName { get; set; }
         [Required(ErrorMessage = "Username is Required")]
        public string username { get; set; }

        [Required(ErrorMessage = "UserType is Required")]
        public string? userType { get; set; } // e.g., Admin, Operator, etc.


        [Required(ErrorMessage = "Password is Required")]
        public string? password { get; set; }
 
        [Required(ErrorMessage = "Specialization Required")]
        public string? specialization{ get; set; }
 
        [Required(ErrorMessage = "Contact is Required")]
        public string? phoneNumber{ get; set; }
 
        [Required(ErrorMessage = "Email is Required")]
        public string? email{ get; set; }
 
        [Required(ErrorMessage = "Department is required")]
        public int departmentID { get; set; }
        [ForeignKey("DepartmentID")]
       
        [Required(ErrorMessage = "Doctor type is required")]
        public string? doctorType { get; set;}    
       /* public ICollection<Schedule> Schedules { get; set; }

        public Doctor()
        {
            Schedules = new HashSet<Schedule>();
        }*/
    }
}
    
        