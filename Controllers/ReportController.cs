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

    
    [Authorize(Roles = "Admin, Staff")]
    public class ReportController : ControllerBase
    {
       private readonly IReport _reportService; 

 

        public ReportController(IReport reportService) 

        { 

            _reportService = reportService; 

        } 

 

        [HttpGet("admitted-patients")] 

        public async Task<ActionResult<IEnumerable<Patient>>> GetAdmittedPatients() 

        { 

            var patients = await _reportService.GetAdmittedPatientsAsync(); 

            return Ok(patients); 

        } 

 

        [HttpGet("discharged-patients")] 

        public async Task<ActionResult<IEnumerable<Patient>>> GetDischargedPatients() 

        { 

            var patients = await _reportService.GetDischargedPatientsAsync(); 

            return Ok(patients); 

        } 

 

        [HttpGet("bills-by-date-range")] 

        public async Task<ActionResult<IEnumerable<Bill>>> GetBillsByDateRange(DateTime startDate, DateTime endDate) 

        { 

            var bills = await _reportService.GetBillsByDateRangeAsync(startDate, endDate); 

            return Ok(bills); 

        } 

 

        [HttpGet("bills-by-room-type")] 

        public async Task<ActionResult<IEnumerable<Bill>>> GetBillsByRoomType(string roomType) 

        { 

            var bills = await _reportService.GetBillsByRoomTypeAsync(roomType); 

            return Ok(bills); 

        } 

    } 

} 