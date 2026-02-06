using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models;

namespace HospitalManagement.Interfaces
{
    public interface IPayment
    {
            Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<Payment> GetPaymentByIdAsync(int id);
        Task<Payment> GetPaymentByPatientIdAsync(int patientId);
        Task<Payment> GetPaymentByBillIdAsync(int billId);
        Task AddPaymentAsync(Payment payment);
        Task UpdatePaymentAsync(Payment payment);
        Task DeletePaymentAsync(int id);
        Task<bool> CheckPaymentExistsAsync(int billId);
        
    }
}