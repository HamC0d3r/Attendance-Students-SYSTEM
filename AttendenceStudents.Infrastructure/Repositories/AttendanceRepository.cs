using Attendance.Infrastructure.Interfaces;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Attendance.Infrastructure.Repositories
{
    public class AttendanceRepository : Repository<AttendanceRecord>, IAttendanceRepository
    {
        public AttendanceRepository(AppDbContext db) : base(db) { }

        public async Task<bool> ExistsAsync(int sessionId, int studentId)
            => await _set.AnyAsync(a => a.AttendanceSessionId == sessionId && a.StudentId == studentId);

        public async Task<IEnumerable<AttendanceRecord>> GetByFiltersAsync(int? sessionId, string? studentNumber, DateTime? from, DateTime? to)
        {
            var q = _set.Include(a => a.Student).Include(a => a.AttendanceSession).AsQueryable();
            if (sessionId.HasValue) q = q.Where(a => a.AttendanceSessionId == sessionId.Value);
            if (!string.IsNullOrWhiteSpace(studentNumber)) q = q.Where(a => a.Student.StudentNumber.Contains(studentNumber));
            if (from.HasValue) q = q.Where(a => a.Timestamp >= from.Value);
            if (to.HasValue) q = q.Where(a => a.Timestamp <= to.Value);
            return await q.ToListAsync();
        }
    }
}
