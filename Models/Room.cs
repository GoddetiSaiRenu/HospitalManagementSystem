using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class Room
    {
 
        [Key]
        public int RoomID { get; set; }

        [Required(ErrorMessage = "Room type is required")]
        [StringLength(50, ErrorMessage = "Room type cannot be longer than 50 characters")]
        public string? RoomType { get; set; }

        

        // Define room rates as constants
        public const decimal GeneralWardRoomRate = 1000;
        public const decimal PrivateRoomRate = 2000;
        public const decimal IcuRoomRate = 5000;
        public const decimal StepDownRoomRate = 3000;
        public const decimal IsolationRoomRate = 4000;
        public const decimal SpecializedRoomRate = 2500;

        // Property to access the room rate based on the room type
        [NotMapped] // Not mapped to the database
        public decimal RoomRate
        {
            get
            {
                // Retrieve the room rate based on the room type
                return RoomType switch
                {
                    "GeneralWard" => GeneralWardRoomRate,
                    "Private" => PrivateRoomRate,
                    "ICU" => IcuRoomRate,
                    "StepDown" => StepDownRoomRate,
                    "Isolation" => IsolationRoomRate,
                    "Specialized" => SpecializedRoomRate,
                    _ => 0 // Handle unknown room types
                };
            }
        }

        [Required]
        public bool IsOccupied { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
    }
}
