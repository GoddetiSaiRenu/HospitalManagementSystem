using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Data;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Repositories
{
    public class PaymentRepository : IPayment
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
        {
            return await _context.Payments.ToListAsync();
        }

        public async Task<Payment> GetPaymentByIdAsync(int id)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.PaymentID == id);
        }

        public async Task<Payment> GetPaymentByPatientIdAsync(int patientID)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.PatientID == patientID);
        }

        public async Task<Payment> GetPaymentByBillIdAsync(int billID)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.BillID == billID);
        }
        public async Task AddPaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePaymentAsync(Payment payment)
        {
            _context.Entry(payment).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeletePaymentAsync(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }
        }

         public async Task<bool> CheckPaymentExistsAsync(int billId)
        {
            return await _context.Payments.AnyAsync(p => p.BillID == billId);
        }
    }
}
