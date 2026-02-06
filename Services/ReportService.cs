using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;

namespace HospitalManagement.Services
{
    public class ReportService: IReport
    {
         private readonly IReport _reportRepository; 

 

        public ReportService(IReport reportRepository) 

        { 

            _reportRepository = reportRepository; 

        } 

 

        public async Task<IEnumerable<Patient>> GetAdmittedPatientsAsync() 

        { 

            return await _reportRepository.GetAdmittedPatientsAsync(); 

        } 

 

        public async Task<IEnumerable<Patient>> GetDischargedPatientsAsync() 

        { 

            return await _reportRepository.GetDischargedPatientsAsync(); 

        } 

 

        public async Task<IEnumerable<Bill>> GetBillsByDateRangeAsync(DateTime startDate, DateTime endDate) 

        { 

            return await _reportRepository.GetBillsByDateRangeAsync(startDate, endDate); 

        } 

 

        public async Task<IEnumerable<Bill>> GetBillsByRoomTypeAsync(string roomType) 

        { 

            return await _reportRepository.GetBillsByRoomTypeAsync(roomType); 

        } 

    } 

} 