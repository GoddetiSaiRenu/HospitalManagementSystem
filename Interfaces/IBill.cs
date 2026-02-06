using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models;

namespace HospitalManagement.Interfaces
{
    public interface IBill
    {
 Task<IEnumerable<Bill>> GetAllAsync();
        Task<Bill> GetByIdAsync(int id);
        Task AddAsync(Bill bill);
      //  Task AddBillAsync(Bill bill);
        Task UpdateAsync(Bill bill);
        Task DeleteAsync(int id);
    }
}