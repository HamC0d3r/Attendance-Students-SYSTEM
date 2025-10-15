using Attendance.Core.Entities;


namespace Attendance.Infrastructure.Interfaces
{
    public interface ISessionRepository : IRepository<AttendanceSession>
    {
        Task<AttendanceSession?> GetActiveSessionAsync();
    }
}

