using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Threading.Tasks;
using HospitalManagement.Interfaces;
using HospitalManagement.Data;
using HospitalManagement.Models;


namespace HospitalManagement.Services
{
    public class BillService
    {
    
        private readonly IPatient _patientRepository;
        private readonly IRoom _roomRepository;
        private readonly ApplicationDbContext _context;

        public BillService(IPatient patientRepository, IRoom roomRepository, ApplicationDbContext context)
        {
            _patientRepository = patientRepository ?? throw new ArgumentNullException(nameof(patientRepository));
            _roomRepository = roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
 
        public async Task<Bill> GenerateBillAsync(int patientId, decimal doctorFee, decimal medicineFee)
        {
            // Get the patient and room details
            var patient = await _patientRepository.GetPatientByIdAsync(patientId);
            if (patient == null)
            {
                throw new ArgumentException("Invalid patient ID");
            }
 
            var room = await _roomRepository.GetRoomByIdAsync(patient.RoomID);
            if (room == null)
            {
                throw new ArgumentException("Invalid room ID");
            }
 
            // Calculate the room charges
            var stayDuration = (patient.DischargeDate ?? DateTime.Now).Subtract(patient.AdmissionDate).Days;
            if (stayDuration == 0)
            {
                stayDuration = 1; // Minimum stay duration is 1 day
            }
            decimal roomCharges = room.RoomRate * stayDuration;
 
            // Calculate the grand total
            decimal grandTotal = roomCharges + doctorFee + medicineFee;
 
            // Create the bill
            Bill bill = new Bill
            {
                PatientID = patient.PatientID,
                RoomID = room.RoomID,
                RoomCharges = roomCharges,
                DoctorCharges = doctorFee,
                MedicineCharges = medicineFee,
                TotalAmount = grandTotal,
                AdmittedDays = stayDuration,
                BillDate = DateTime.Now
            };
 
            // Add the bill to the context and save changes
            _context.Bills.Add(bill);
            await _context.SaveChangesAsync(); // Save the bill to the database
 
            return bill;
        }
    }
}