using Attendance.API.Filters;
using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Attendance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly IStudentRepository _studentRepo;

        public StudentController(IStudentService studentService, IStudentRepository studentRepo)
        {
            _studentService = studentService;
            _studentRepo = studentRepo;
        }

        [HttpGet("list")]
        [AuthorizeSession]
        public async Task<IActionResult> List()
        {
            var students = await _studentService.GetAllAsync();
            return Ok(new { status = "Success", data = students });
        }

        // Optional: Add single student
        [HttpPost("add")]
        [AuthorizeSession]
        public async Task<IActionResult> Add([FromForm] string studentNumber, [FromForm] string fullName, [FromForm] string? email)
        {
            if (string.IsNullOrWhiteSpace(studentNumber) || string.IsNullOrWhiteSpace(fullName))
                return BadRequest(new { status = "Error", message = "Student number and full name are required" });

            
            var existing = await _studentRepo.GetByStudentNumberAsync(studentNumber);
            
            if (existing != null) 
                return Conflict(new { status = "Error", message = "Student already exists" });

            await _studentRepo.AddAsync(new Attendance.Core.Entities.Student { StudentNumber = studentNumber, FullName = fullName, Email = email });
            
            await _studentRepo.SaveChangesAsync();

            return Ok(new { status = "Success", message = "Student added successfully" });
        }
    }
}