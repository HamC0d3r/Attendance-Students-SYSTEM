using Attendance.API.Filters;
using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Attendance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeviceController : ControllerBase
    {
        private readonly IDeviceService _deviceService;
        private readonly IStudentService _studentService;
        private readonly IDeviceRepository _deviceRepo;

        public DeviceController(IDeviceService deviceService, IStudentService studentService, IDeviceRepository deviceRepo)
        {
            _deviceService = deviceService;
            _studentService = studentService;
            _deviceRepo = deviceRepo;
        }

        // register: studentNumber + fingerprint  => will create binding pending approval
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] string studentNumber, [FromForm] string fingerprint)
        {
            if (string.IsNullOrWhiteSpace(studentNumber) || string.IsNullOrWhiteSpace(fingerprint))
                return BadRequest(new { status = "Error", message = "Missing required data" });

            var student = await _studentService.GetByStudentNumberAsync(studentNumber.Trim());
            if (student == null) return NotFound(new { status = "Error", message = "Student not found" });

            await _deviceService.BindDeviceForStudentAsync(student.StudentId, fingerprint.Trim());
            return Ok(new { status = "Success", message = "Device registered successfully, waiting for instructor approval" });
        }

        // quick check: is this device approved for that student?
        [HttpGet("check")]
        public async Task<IActionResult> Check([FromQuery] string studentNumber, [FromQuery] string fingerprint)
        {
            if (string.IsNullOrWhiteSpace(studentNumber) || string.IsNullOrWhiteSpace(fingerprint))
                return BadRequest(new { status = "Error", message = "Missing required data" });

            var student = await _studentService.GetByStudentNumberAsync(studentNumber.Trim());
            if (student == null) return NotFound(new { status = "Error", message = "Student not found" });

            var ok = await _deviceService.VerifyDeviceForStudentAsync(student.StudentId, fingerprint.Trim());
            if (ok) return Ok(new { status = "Success", message = "Device is approved for this student" });
            return Ok(new { status = "Failed", message = "Device is not approved" });
        }

        // approve a pending device binding (instructor only)
        [HttpPost("approve/{bindingId}")]
        [AuthorizeSession]
        public async Task<IActionResult> Approve(int bindingId)
        {
            await _deviceService.ApproveDeviceBindingAsync(bindingId);
            return Ok(new { status = "Success", message = "Device approved successfully" });
        }

        // list pending bindings (instructor)
        [HttpGet("pending")]
        [AuthorizeSession]
        public async Task<IActionResult> Pending()
        {
            // direct call to repo to fetch pending (we'll implement simply)
            var list = (await _deviceRepo.GetAllAsync()).Where(d => !d.IsActive).Select(d => new {
                d.DeviceBindingId,
                d.StudentId,
                d.DeviceFingerprint,
                d.BoundAt
            });
            return Ok(new { status = "Success", data = list });
        }
    }
}