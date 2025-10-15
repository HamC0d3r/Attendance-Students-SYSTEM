using Attendance.Infrastructure.Interfaces;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Attendance.Infrastructure.Repositories
{
    public class SessionRepository : Repository<AttendanceSession>, ISessionRepository
    {
        public SessionRepository(AppDbContext db) : base(db) { }

        public async Task<AttendanceSession?> GetActiveSessionAsync()
            => await _set.Include(s => s.AttendanceRecords).FirstOrDefaultAsync(s => s.IsActive);
    }
}
