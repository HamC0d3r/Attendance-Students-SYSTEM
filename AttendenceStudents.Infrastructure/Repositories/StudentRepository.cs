using Attendance.Infrastructure.Interfaces;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Attendance.Infrastructure.Repositories
{
    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        public StudentRepository(AppDbContext db) : base(db) { }

        public async Task<Student?> GetByStudentNumberAsync(string studentNumber)
        {
            return await _set.Include(s => s.DeviceBinding)
                             .Include(s => s.AttendanceRecords)
                             .FirstOrDefaultAsync(s => s.StudentNumber == studentNumber);
        }

        public async Task<IEnumerable<Student>> FilterAsync(string? studentNumber, string? name, int? maxAbsences)
        {
            var q = _set.Include(s => s.AttendanceRecords).AsQueryable();
            if (!string.IsNullOrWhiteSpace(studentNumber)) q = q.Where(s => s.StudentNumber.Contains(studentNumber));
            if (!string.IsNullOrWhiteSpace(name)) q = q.Where(s => s.FullName.Contains(name));
            if (maxAbsences.HasValue)
                q = q.Where(s => s.AttendanceRecords.Count(ar => !ar.IsPresent) <= maxAbsences.Value);
            return await q.ToListAsync();
        }
    }
}
