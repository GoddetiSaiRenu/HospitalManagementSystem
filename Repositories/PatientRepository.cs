using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 using HospitalManagement.Data;
 using HospitalManagement.Interfaces;
namespace HospitalManagement.Repositories;

    public class PatientRepository : IPatient
    {

        
        private readonly ApplicationDbContext _context;
        private readonly IRoom _roomRepository;
 
        public PatientRepository(ApplicationDbContext context, IRoom roomRepository)
        {
            _context = context;
            _roomRepository = roomRepository;
        }
        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _context.Patients.ToListAsync();
        }
 
        public async Task<Patient> GetPatientByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }
 
        public async Task<bool> PatientExistsAsync(int id)
        {
            return await _context.Patients.AnyAsync(e => e.PatientID== id);
        }
 
        public async Task AddPatientAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
        }
       
        public async Task<bool> UpdatePatientAsync(Patient patient)
        {
            _context.Entry(patient).State = EntityState.Modified;
 
            if (patient.DischargeDate.HasValue)
            {
                // Update the room status if the patient is discharged
                var room = await _context.Rooms.FindAsync(patient.RoomID);
                if (room != null)
                {
                    room.IsOccupied = false;
                    _context.Entry(room).State = EntityState.Modified;
                }
            }
            else
            {
                var room = await _context.Rooms.FindAsync(patient.RoomID);
                if (room != null)
                {
                    room.IsOccupied = true;
                    _context.Entry(room).State = EntityState.Modified;
                }
            }
 
            await _context.SaveChangesAsync();
            return true; // Update successful
        }
        public async Task DeletePatientAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
        }
 
    }
