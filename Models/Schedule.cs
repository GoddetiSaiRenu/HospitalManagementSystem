using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalManagement.Models
{
    public class Schedule
    {
         [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
          public int ScheduleID { get; set; }
          
        [Required]
        public int DoctorID { get; set; }
        [ForeignKey("DoctorID")]
    public DateTime Date { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public string Description { get; set; }

     
        
    }
}