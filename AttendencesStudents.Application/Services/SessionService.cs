using Attendance.Application.Interfaces;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Attendance.Infrastructure.Interfaces;

namespace Attendance.Application.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _repo;
        public SessionService(ISessionRepository repo) { _repo = repo; }

        public async Task<AttendanceSession> StartSessionAsync(int instructorId, int durationMinutes)
        {
            var active = await _repo.GetActiveSessionAsync();
            if (active != null)
            {
                active.IsActive = false;
                active.EndTime = DateTime.UtcNow;
                _repo.Update(active);
                await _repo.SaveChangesAsync();
            }

            var s = new AttendanceSession
            {
                InstructorId = instructorId,
                StartTime = DateTime.UtcNow,
                DurationMinutes = durationMinutes,
                EndTime = DateTime.UtcNow.AddMinutes(durationMinutes),
                IsActive = true,
                Title = $"جلسة {DateTime.UtcNow:yyyyMMdd_HHmm}"
            };
            await _repo.AddAsync(s);
            await _repo.SaveChangesAsync();
            return s;
        }

        public async Task<bool> EndSessionAsync(int sessionId)
        {
            var s = await _repo.GetByIdAsync(sessionId);
            if (s == null) return false;
            s.IsActive = false;
            s.EndTime = DateTime.UtcNow;
            _repo.Update(s);
            await _repo.SaveChangesAsync();
            return true;
        }

        public Task<AttendanceSession?> GetActiveSessionAsync() => _repo.GetActiveSessionAsync();
        public Task<IEnumerable<AttendanceSession>> GetAllSessionsAsync() => _repo.GetAllAsync();
    }
}
