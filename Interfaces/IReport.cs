using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models;

namespace HospitalManagement.Interfaces
{
    public interface IReport
    {
        Task<IEnumerable<Patient>> GetAdmittedPatientsAsync(); 

        Task<IEnumerable<Patient>> GetDischargedPatientsAsync(); 

        Task<IEnumerable<Bill>> GetBillsByDateRangeAsync(DateTime startDate, DateTime endDate); 

        Task<IEnumerable<Bill>> GetBillsByRoomTypeAsync(string roomType); 

   
        
    }
}