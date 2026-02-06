using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using HospitalManagement.Data;
using HospitalManagement.Models;



namespace HospitalManagement.Controllers
{
    //[Route("[controller]")]
     [Route("api/[controller]")]
   //  [Authorize(Roles = "Admin")]
    [ApiController]
    public class AdminController : Controller
    {
    
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
 
        public AdminController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
 
        [HttpPost("login")]
        public async Task<ActionResult> AdminLogin(Login login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
 
            var admin = await _context.Admins.FirstOrDefaultAsync(x => x.username == login.Username && x.password == login.Password);
 
            if (admin == null)
            {
                return Unauthorized("Invalid username or password.");
            }
 
            // Here you can implement JWT token generation or any other authorization mechanism
 
            var token = GenerateJwtToken(admin.username, admin.userType);
            return Ok(new { Message = "Login is successful.", Token = token });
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
}
    
 

       /* private readonly ILogger<AdminController> _logger;

        public AdminController(ILogger<AdminController> logger)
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