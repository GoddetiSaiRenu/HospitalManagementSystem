using System; 

using System.ComponentModel.DataAnnotations; 

using System.ComponentModel.DataAnnotations.Schema; 

namespace HospitalManagement.Models; 

 

public class Department 

{ 

        [Key] 

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 

        public int DepartmentID { get; set; } 

         [Required(ErrorMessage = "Department name is required")] 

        [StringLength(100, ErrorMessage = "Department name cannot be longer than 100 characters")] 

        public string? DepartmentName { get; set; } 

} 