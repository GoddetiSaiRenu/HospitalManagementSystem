/*using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;

namespace HospitalManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class RegisterController : Controller
    {
   
        private readonly ApplicationDbContext _context;

        public RegisterController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("RegisterStaff")]
        public async Task<IActionResult> RegisterStaff([FromBody] Staff staff)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingStaff = await _context.Staffs.FirstOrDefaultAsync(s => s.Username == staff.Username);
            if (existingStaff != null)
            {
                return Conflict("Username already exists.");
            }

            _context.Staffs.Add(staff);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Registration successful.", Staff = staff });
        }
    }
}*/



       /* private readonly ILogger<RegisterController> _logger;

        public RegisterController(ILogger<RegisterController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}*/