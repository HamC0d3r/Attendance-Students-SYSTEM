using Attendance.API.Filters;
using Attendance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;
        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        /// <summary>
        /// Student scans QR then lands on record.html where he enters his StudentNumber.
        /// Frontend should collect fingerprint and post here:
        /// POST /api/attendance/record
        /// body: studentNumber, fingerprint
        /// </summary>
        [HttpPost("record")]
        public async Task<IActionResult> Record([FromForm] string studentNumber, [FromForm] string fingerprint)
        {
            if (string.IsNullOrWhiteSpace(studentNumber) || string.IsNullOrWhiteSpace(fingerprint))
                return BadRequest(new { status = "Error", message = "Student information or device fingerprint is missing" });

            var result = await _attendanceService.RecordAttendanceAsync(studentNumber.Trim(), fingerprint.Trim());

            return result switch
            {
                "SessionClosed" => BadRequest(new { status = "Failed", message = "Session is currently closed" }),
                "InvalidStudent" => NotFound(new { status = "Failed", message = "Student not found" }),
                "DeviceNotBound" => Ok(new { status = "Pending", message = "Device registered successfully, waiting for instructor approval" }),
                "DevicePendingApproval" => Ok(new { status = "Pending", message = "Device is registered and pending approval" }),
                "DeviceMismatch" => BadRequest(new { status = "Failed", message = "Device does not match registered device" }),
                "AlreadyRecorded" => Ok(new { status = "Duplicate", message = "Attendance already recorded for this session" }),
                "Success" => Ok(new { status = "Success", message = "Attendance recorded successfully" }),
                _ => StatusCode(500, new { status = "Error", message = "Unexpected error occurred" })
            };
        }

        [HttpGet("list")]
        [AuthorizeSession]
        public async Task<IActionResult> List([FromQuery] int? sessionId, [FromQuery] string? studentNumber, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var list = await _attendanceService.GetAttendanceListAsync(sessionId, studentNumber, from, to);
            
            return Ok(new { status = "Success", data = list });
        }

        [HttpGet("stats")]
        [AuthorizeSession]
        public async Task<IActionResult> Stats([FromQuery] int? sessionId)
        {
            var list = await _attendanceService.GetAttendanceListAsync(sessionId, null, null, null);
            
            int present = list is System.Collections.ICollection col ? col.Count : list.Count();

            // total students
            // We will resolve total via service: (we can add a call, but to keep simple: return present count)
            return Ok(new { status = "Success", data = new { present } });
        }
    }
}