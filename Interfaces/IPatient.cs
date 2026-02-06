using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models;

namespace HospitalManagement.Interfaces
{
    public interface IPatient
    {
          Task<IEnumerable<Patient>> GetAllPatientsAsync();
        Task<Patient> GetPatientByIdAsync(int id);
        Task<bool> PatientExistsAsync(int id);
        Task AddPatientAsync(Patient patient);
        Task<bool> UpdatePatientAsync(Patient patient);
        Task DeletePatientAsync(int id);
    }
}