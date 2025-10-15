using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Repositories;
using Attendance.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Attendance.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly ISessionRepository _sessionRepo;
        private readonly IStudentRepository _studentRepo;
        private readonly IDeviceRepository _deviceRepo;

        public AttendanceService(
            IAttendanceRepository attendanceRepo,
            ISessionRepository sessionRepo,
            IStudentRepository studentRepo,
            IDeviceRepository deviceRepo)
        {
            _attendanceRepo = attendanceRepo;
            _sessionRepo = sessionRepo;
            _studentRepo = studentRepo;
            _deviceRepo = deviceRepo;
        }

        /// <summary>
        /// Return codes:
        /// - "SessionClosed"  => no active session
        /// - "InvalidStudent" => student not found
        /// - "DeviceNotBound" => no binding exist (we will create pending binding)
        /// - "DevicePendingApproval" => binding exists but not approved yet
        /// - "DeviceMismatch" => fingerprint doesn't match
        /// - "AlreadyRecorded" => student already recorded for this session
        /// - "Success" => attendance recorded
        /// </summary>
        public async Task<string> RecordAttendanceAsync(string studentNumber, string deviceFingerprint)
        {
            var session = await _sessionRepo.GetActiveSessionAsync();
            if (session == null) return "SessionClosed";

            var student = await _studentRepo.GetByStudentNumberAsync(studentNumber);
            if (student == null) return "InvalidStudent";

            var device = await _deviceRepo.GetByStudentIdAsync(student.StudentId);
            if (device == null)
            {
                // bind as pending (require approval)
                await _deviceRepo.BindDeviceAsync(student.StudentId, deviceFingerprint, requireApproval: true);
                return "DeviceNotBound";
            }

            if (!device.IsActive) return "DevicePendingApproval";

            if (device.DeviceFingerprint != deviceFingerprint) return "DeviceMismatch";

            var already = await _attendanceRepo.ExistsAsync(session.AttendanceSessionId, student.StudentId);
            if (already) return "AlreadyRecorded";

            await _attendanceRepo.AddAsync(new Core.Entities.AttendanceRecord
            {
                AttendanceSessionId = session.AttendanceSessionId,
                StudentId = student.StudentId,
                DeviceFingerprint = deviceFingerprint,
                Timestamp = DateTime.UtcNow,
                IsPresent = true
            });
            await _attendanceRepo.SaveChangesAsync();
            return "Success";
        }

        public async Task<IEnumerable<object>> GetAttendanceListAsync(int? sessionId, string? studentNumber, DateTime? from, DateTime? to)
        {
            var list = await _attendanceRepo.GetByFiltersAsync(sessionId, studentNumber, from, to);
            
            // project minimal DTOs for front-end
            return list.Select(a => new
            {
                a.AttendanceRecordId,
                a.Timestamp,
                a.DeviceFingerprint,
                Student = new { a.Student.StudentNumber, a.Student.FullName, a.Student.Email },
                Session = new { a.AttendanceSession.AttendanceSessionId, a.AttendanceSession.Title }
            }).ToList<object>();
        }
    }
}
