using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using HospitalManagement.Services;



namespace HospitalManagement.Controllers
{
  
   [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
          private readonly IBill _billRepository;   
          private readonly BillService _billingService;
 
 
        public BillController(IBill billRepository,BillService billingService)
        {
            _billRepository = billRepository;
            _billingService = billingService;
        }
       
         [Authorize(Roles = "Admin, Staff")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bill>>> GetBills()
        {
            var bills = await _billRepository.GetAllAsync();
            return Ok(bills);
        }
 
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Staff")]
        public async Task<ActionResult<Bill>> GetBill(int id)
        {
            var bill = await _billRepository.GetByIdAsync(id);
 
            if (bill == null)
            {
                return NotFound();
            }
 
            return Ok(bill);
        }
 
       
 
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBill(int id, Bill bill)
        {
            if (id != bill.BillID)
            {
                return BadRequest();
            }
 
            await _billRepository.UpdateAsync(bill);
 
             return Ok(new { Message = "Bill updated successfully." });
        }
 
        [HttpDelete("{id}")]
       [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBill(int id)
        {
            await _billRepository.DeleteAsync(id);
           return Ok(new { Message = "Bill deleted successfully." });
        }

        [HttpPost("GenerateBill/{patientID}/{doctorFee}/{medicineFee}")]
        
        [Authorize(Roles = "Admin, Staff")]
        public async Task<IActionResult> GenerateBill(int patientID, decimal doctorFee, decimal medicineFee)
        {
            try
            {
                var bill = await _billingService.GenerateBillAsync(patientID, doctorFee, medicineFee);
                return Ok(bill);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while generating the bill.");
            }
        }
    
    }
}
 