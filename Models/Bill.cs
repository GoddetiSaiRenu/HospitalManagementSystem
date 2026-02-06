using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class Bill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BillID { get; set; }
 
        [ForeignKey("Patient")]
        public int PatientID { get; set; }
 
        [ForeignKey("Room")]
        public int RoomID { get; set; }
 
        private decimal doctorCharges;
        private decimal medicineCharges;
        private int admittedDays;
        private decimal roomCharges;
        private decimal totalAmount;
 
        [Required(ErrorMessage = "Doctor charges are required.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Doctor charges must be a non-negative value.")]
        public decimal DoctorCharges
        {
            get => doctorCharges;
            set
            {
                doctorCharges = value;
                ComputeTotalAmount();
            }
        }
 
        [Required(ErrorMessage = "Medicine charges are required.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Medicine charges must be a non-negative value.")]
        public decimal MedicineCharges
        {
            get => medicineCharges;
            set
            {
                medicineCharges = value;
                ComputeTotalAmount();
            }
        }
 
        [Required(ErrorMessage = "Number of days admitted in the hospital is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Admitted days must be a non-negative value.")]
        public int AdmittedDays
        {
            get => admittedDays;
            set
            {
                admittedDays = value;
                ComputeTotalAmount();
            }
        }
 
        [Required(ErrorMessage = "Room charges per day are required.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Room charges must be a non-negative value.")]
        public decimal RoomCharges
        {
            get => roomCharges;
            set
            {
                roomCharges = value;
                ComputeTotalAmount();
            }
        }
 
        [Required(ErrorMessage = "Bill date is required.")]
        public DateTime BillDate { get; set; }
 
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get => totalAmount;
            set => totalAmount = value;  }
 
        private void ComputeTotalAmount()
        {
            totalAmount = DoctorCharges + MedicineCharges + (RoomCharges * AdmittedDays);
        }
    
    }
}
