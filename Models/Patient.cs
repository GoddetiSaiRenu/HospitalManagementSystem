using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System; 

using System.ComponentModel.DataAnnotations; 

using System.ComponentModel.DataAnnotations.Schema; 

namespace HospitalManagement.Models
{
public class Patient 

{ 
         [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PatientID { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100, ErrorMessage = "Patient name cannot be longer than 100 characters")]
        public string? Name { get; set; }

         [Required(ErrorMessage = "Age is required")]
        [Range(0, 150, ErrorMessage = "Age must be between 0 and 150")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(10, ErrorMessage = "Gender cannot be longer than 10 characters")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Contact number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Invalid phone number")]
        public string? ContactNumber { get; set; }


        [Required(ErrorMessage = "Disease is required")]
        [StringLength(100, ErrorMessage = "Disease cannot be longer than 100 characters")]
        public string? Disease { get; set; }

        [Required(ErrorMessage = "Refer by doctor is required")]
        [StringLength(100, ErrorMessage = "Doctor name cannot be longer than 100 characters")]
          public string? ReferdBy { get; set; }

          [Required(ErrorMessage = "Blood group is required")]
        [StringLength(3, ErrorMessage = "Blood group cannot be longer than 3 characters")]
        public string? BloodGroup { get; set; }
      

        [Required(ErrorMessage = "Admission date is required")]
        [DataType(DataType.Date)]
        public DateTime AdmissionDate { get; set; }

        [DataType(DataType.Date)]
          public DateTime? DischargeDate { get; set; }
   
   
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }

        [ForeignKey("Room")]
        public int RoomID { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorID { get; set; }
    }
}
