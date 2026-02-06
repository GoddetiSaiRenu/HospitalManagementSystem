
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using HospitalManagement.Data;
using HospitalManagement.Models;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
namespace HospitalManagement.Controllers;
 [Route("api/[controller]")]
    [ApiController]

  
    public class LoginController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public LoginController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin(AdminLoginDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var admin = await _context.Admins
                .FirstOrDefaultAsync(x => x.username == login.UserName && x.password == login.Password);

            if (admin == null)
            {
                return Unauthorized("Invalid username or password.");
            }
            int adminID = admin.adminID;

            var token = GenerateJwtToken(admin.username, "Admin" );
            return Ok(new { Message = "Admin login is successful.", Token = token, Role = "Admin", adminID });
        }

        [HttpPost("doctor-login")]
        public async Task<IActionResult> DoctorLogin(DoctorLoginDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(x => x.username == login.UserName && x.password == login.Password);

            if (doctor == null)
            {
                return Unauthorized("Invalid username or password.");
            }

             int doctorID = doctor.doctorID;


            var token = GenerateJwtToken(doctor.username, "Doctor");
            return Ok(new { Message = "Doctor login is successful.", Token = token, Role = "Doctor", doctorID });
        }

        [HttpPost("staff-login")]
        public async Task<IActionResult> StaffLogin(StaffLoginDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var staff = await _context.Staffs
                .FirstOrDefaultAsync(x => x.username == login.UserName && x.password == login.Password);

            if (staff == null)
            {
                return Unauthorized("Invalid username or password.");
            }
            int staffID = staff.staffID;

            var token = GenerateJwtToken(staff.username, "Staff");
            return Ok(new { Message = "Staff login is successful.", Token = token, Role = "Staff", staffID });
        }

        private string GenerateJwtToken(string username, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
             var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public class AdminLoginDto
        {
            public string? UserName { get; set; }
            public string? Password { get; set; }
        }

        public class DoctorLoginDto
        {
            public string? UserName { get; set; }
            public string? Password { get; set; }
        }

        public class StaffLoginDto
        {
            public string? UserName { get; set; }
            public string? Password { get; set; }
        }
    }

/*
public class LoginController:ControllerBase
{
       private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
           public LoginController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        
        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin(AdminLoginDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var admin = await _context.Admins.FirstOrDefaultAsync(x => x.UserName == login.UserName && x.Password == login.Password);

            if (admin == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            var token = GenerateJwtToken(admin.UserName, "Admin");
            return Ok(new { Message = "Admin login is successful.", Token = token });

        }
          // DTO classes
        public class AdminLoginDto
        {
            public string? UserName { get; set; }
            public string? Password { get; set; }
        }

         public class DoctorLoginDto
        {
            public string? UserName { get; set; }
            public string? Password { get; set; }
        }

        public class StaffLoginDto
        {
            public string? UserName { get; set; }
            public string? Password { get; set; }
        }
        [HttpPost("doctor-login")]
        public async Task<IActionResult> DoctoLogin(DoctorLoginDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var admin = await _context.Doctors.FirstOrDefaultAsync(x => x.username == login.UserName && x.password == login.Password);

            if (admin == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            var token = GenerateJwtToken(admin.username, "Doctor");
            return Ok(new { Message = "Doctor login is successful.", Token = token });
        }
        [HttpPost("staff-login")]
        public async Task<IActionResult> StaffLogin(StaffLoginDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var admin = await _context.Staffs.FirstOrDefaultAsync(x => x.username == login.UserName && x.password == login.Password);

            if (admin == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            var token = GenerateJwtToken(admin.username, "Staff");
            return Ok(new { Message = "Staff login is successful.", Token = token });
        }
          private string GenerateJwtToken(string username, string userType)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, userType),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

      
    }


*/
/*using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace HospitalManagement.Controllers
{
   [Route("api/[controller]")]
    [ApiController]
    public class LoginController : Controller
    {

          private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public LoginController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("Please Login")]
        public async Task<IActionResult> Login([FromBody] Login login)
        {
            var user = await _context.Staffs.FirstOrDefaultAsync(u => u.Username == login.Username);

            if (user == null || user.Password != login.Password)
            {
                return Unauthorized("Invalid credentials.");
            }
            int staffID = user.StaffID;
            var token = GenerateJwtToken(user.Username);
            return Ok(new { Message = "Login is successful.", Token = token , staffID});
        }

        private string GenerateJwtToken(string username)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }*/
       /* private readonly ILogger<LoginController> _logger;

        public LoginController(ILogger<LoginController> logger)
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
    }*/
