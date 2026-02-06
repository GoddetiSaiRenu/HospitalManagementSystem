using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HospitalManagement.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class PaymentController : ControllerBase
    {
        private readonly IPayment _paymentRepository;

        public PaymentController(IPayment paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
        {
            return Ok(await _paymentRepository.GetAllPaymentsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Payment>> GetPayment(int id)
        {
            var payment = await _paymentRepository.GetPaymentByIdAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            return Ok(payment);
        }

        [HttpGet("patient/{patientid}")]
        public async Task<ActionResult<Payment>> GetPaymentByPatientId(int patientid)
        {
            var payment = await _paymentRepository.GetPaymentByPatientIdAsync(patientid);
            if (payment == null)
            {
                return NotFound();
            }
            return Ok(payment);
        }

        [HttpGet("bill/{billid}")]
        public async Task<ActionResult<Payment>> GetPaymentByBillIdAsync(int billid)
        {
            var payment = await _paymentRepository.GetPaymentByBillIdAsync(billid);
             if (payment == null)
            {
                return NotFound();
            }
            return Ok(payment);
        }

        [HttpPost]
        public async Task<ActionResult<Payment>> AddPayment(Payment payment)
        {
            await _paymentRepository.AddPaymentAsync(payment);
            return CreatedAtAction(nameof(GetPayment), new { id = payment.PaymentID }, payment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayment(int id, Payment payment)
        {
            if (id != payment.PaymentID)
            {
                return BadRequest();
            }
            await _paymentRepository.UpdatePaymentAsync(payment);
            return NoContent();
        }
        [HttpGet("exists/{billID}")]
        public async Task<IActionResult> CheckPaymentExists(int billID)
        {
             var paymentExists = await _paymentRepository.CheckPaymentExistsAsync(billID);
            return Ok(paymentExists);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            await _paymentRepository.DeletePaymentAsync(id);
            return NoContent();
        }
    }

}
