using Attendance.API.Filters;
using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System;
using System.IO;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Attendance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService, IConfiguration config)
        {
            _sessionService = sessionService;
            _config = config;
        }

        [HttpPost("start")]
        [AuthorizeSession]
        public async Task<IActionResult> Start([FromForm] int durationMinutes = 15)
        {
            var instructorId = HttpContext.Session.GetInt32("InstructorId");
            
            if (instructorId == null) return Unauthorized(new { status = "Failed", message = "Instructor not logged in" });

            var session = await _sessionService.StartSessionAsync(instructorId.Value, durationMinutes);

            // generate QR code that contains a link to the student record page (example: /record.html?sessionId=xxx)
            var baseUrl = _config["FrontendBaseUrl"];

            var recordUrl = $"{baseUrl}/record.html?sessionId={session.AttendanceSessionId}";

            // ensure directory
            var wwwRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var qrcDir = Path.Combine(wwwRoot, "qrcodes");
            
            if (!Directory.Exists(qrcDir)) 
                Directory.CreateDirectory(qrcDir);

            var fileName = $"session_{session.AttendanceSessionId}_{DateTime.UtcNow.Ticks}.png";
            var filePath = Path.Combine(qrcDir, fileName);

            using (var generator = new QRCodeGenerator())

            using (var data = generator.CreateQrCode(recordUrl, QRCodeGenerator.ECCLevel.Q))

            using (var qr = new PngByteQRCode(data))
            {
                var png = qr.GetGraphic(20);
                
                await System.IO.File.WriteAllBytesAsync(filePath, png);
            }

            var qrUrl = $"{Request.Scheme}://{Request.Host}/qrcodes/{fileName}";

            return Ok(new { status = "Success", message = "Session started successfully", session = session, qrUrl });
        }

        [HttpPost("end/{id}")]
        [AuthorizeSession]
        public async Task<IActionResult> End(int id)
        {
            var ok = await _sessionService.EndSessionAsync(id);
            
            if (!ok) return 
                    NotFound(new { status = "Error", message = "Session not found" });
            
            return Ok(new { status = "Success", message = "Session ended successfully" });
        }

        [HttpGet("active")]
        [AuthorizeSession]
        public async Task<IActionResult> Active()
        {
            var s = await _sessionService.GetActiveSessionAsync();
            
            if (s == null) return 
                    Ok(new { status = "Success", message = "No active session found", data = (object?)null });
            
            return Ok(new { status = "Success", data = s });
        }

        [HttpGet("list")]
        [AuthorizeSession]
        public async Task<IActionResult> List()
        {
            var list = await _sessionService.GetAllSessionsAsync();
            
            return Ok(new { status = "Success", data = list });
        }
    }
}