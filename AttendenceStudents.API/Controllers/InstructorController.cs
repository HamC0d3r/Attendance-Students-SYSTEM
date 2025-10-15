using Attendance.API.Filters;
using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace Attendance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorController : ControllerBase
    {
        private readonly IInstructorService _instructorService;
        private readonly IInstructorRepository _instructorRepo;

        public InstructorController(IInstructorService instructorService, IInstructorRepository instructorRepo)
        {
            _instructorService = instructorService;
            _instructorRepo = instructorRepo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] string username, [FromForm] string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return BadRequest(new { status = "Error", message = "Username or password is missing" });

            var ok = await _instructorService.ValidateCredentialsAsync(username, password);
            if (!ok)
                return Unauthorized(new { status = "Failed", message = "Invalid login credentials" });

            var id = await _instructorService.GetInstructorIdAsync(username);
            HttpContext.Session.SetInt32("InstructorId", id.GetValueOrDefault());
            return Ok(new { status = "Success", message = "Login successful" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { status = "Success", message = "Logout successful" });
        }

        // Register endpoint (optional) - will create instructor (password will be hashed inside repository/service)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] string username, [FromForm] string password, [FromForm] string fullName)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return BadRequest(new { status = "Error", message = "Username and password are required" });

            // check if exists
            var existing = await _instructorRepo.GetByUsernameAsync(username);
            if (existing != null) return Conflict(new { status = "Error", message = "Username already exists" });

            // create
            var inst = new Attendance.Core.Entities.Instructor
            {
                Username = username,
                PasswordHash = password, //BCrypt.Net.BCrypt.HashPassword(password), 
                FullName = fullName
            };

            await _instructorRepo.AddAsync(inst);
            await _instructorRepo.SaveChangesAsync();

            return Ok(new { status = "Success", message = "Instructor account created successfully" });
        }

        [HttpGet("profile")]
        [AuthorizeSession]
        public async Task<IActionResult> Profile()
        {
            var id = HttpContext.Session.GetInt32("InstructorId");
            if (id == null) return Unauthorized(new { status = "Failed", message = "Not logged in" });

            var inst = await _instructorRepo.GetByIdAsync(id.Value);
            if (inst == null) return NotFound(new { status = "Error", message = "Instructor not found" });

            return Ok(new { status = "Success", data = new { inst.InstructorId, inst.Username, inst.FullName } });
        }
    }
}