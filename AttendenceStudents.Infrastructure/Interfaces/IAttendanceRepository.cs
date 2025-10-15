using Attendance.Core.Entities;

namespace Attendance.Infrastructure.Interfaces
{
    public interface IAttendanceRepository : IRepository<AttendanceRecord>
    {
        Task<bool> ExistsAsync(int sessionId, int studentId);
        Task<IEnumerable<AttendanceRecord>> GetByFiltersAsync(int? sessionId, string? studentNumber, DateTime? from, DateTime? to);
    }
}

