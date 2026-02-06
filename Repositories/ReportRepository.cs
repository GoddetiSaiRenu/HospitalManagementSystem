using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Data;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Repositories
{
    public class ReportRepository: IReport
    {
        private readonly ApplicationDbContext _context; 

 

        public ReportRepository(ApplicationDbContext context) 

        { 

            _context = context; 

        } 

 

        public async Task<IEnumerable<Patient>> GetAdmittedPatientsAsync() 

        { 

            return await _context.Patients 

                .Where(p => !p.DischargeDate.HasValue) 

                .ToListAsync(); 

        } 
 

        public async Task<IEnumerable<Patient>> GetDischargedPatientsAsync() 

        { 
            return await _context.Patients 

                .Where(p => p.DischargeDate.HasValue) 

                .ToListAsync(); 

        } 

 

        public async Task<IEnumerable<Bill>> GetBillsByDateRangeAsync(DateTime startDate, DateTime endDate) 

        { 

            return await _context.Bills 

                .Where(b => b.BillDate >= startDate && b.BillDate <= endDate) 

                .ToListAsync(); 

        } 

 

        public async Task<IEnumerable<Bill>> GetBillsByRoomTypeAsync(string roomType) 

        { 

            return await (from bill in _context.Bills 

                          join patient in _context.Patients on bill.PatientID equals patient.PatientID 

                          join room in _context.Rooms on patient.RoomID equals room.RoomID 

                          where room.RoomType == roomType 

                          select bill) 

                         .ToListAsync(); 

        } 

    } 

} 
    