using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Data;
using HospitalManagement.Interfaces;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HospitalManagement.Controllers
{
     [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly ISchedule _scheduleRepository;

        public ScheduleController(ISchedule scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        // GET: api/Schedules
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Schedule>>> GetSchedules()
        {
            return await _scheduleRepository.GetAllSchedulesAsync();
        }

        // GET: api/Schedules/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Schedule>> GetSchedule(int id)
        {
            var schedule = await _scheduleRepository.GetScheduleByIdAsync(id);

            if (schedule == null)
            {
                return NotFound();
            }

            return schedule;
        }

         [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<IEnumerable<Schedule>>> GetSchedulesByDoctorId(int doctorId)
        {
            var schedules = await _scheduleRepository.GetSchedulesByDoctorId(doctorId);
            if (schedules == null)
            {
                return NotFound();
            }
            return Ok(schedules);
        }

        // POST: api/Schedules
        [HttpPost]
        public async Task<ActionResult<Schedule>> PostSchedule(Schedule schedule)
        {
            await _scheduleRepository.CreateScheduleAsync(schedule);

            return CreatedAtAction(nameof(GetSchedule), new { id = schedule.ScheduleID }, schedule);
        }

        // PUT: api/Schedules/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSchedule(int id, Schedule schedule)
        {
            if (id != schedule.ScheduleID)
            {
                return BadRequest();
            }

            try
            {
                await _scheduleRepository.UpdateScheduleAsync(schedule);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _scheduleRepository.ScheduleExistsAsync(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Schedules/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSchedule(int id)
        {
            var schedule = await _scheduleRepository.GetScheduleByIdAsync(id);
            if (schedule == null)
            {
                return NotFound();
            }

            await _scheduleRepository.DeleteScheduleAsync(schedule);

            return NoContent();
        }
    }
}