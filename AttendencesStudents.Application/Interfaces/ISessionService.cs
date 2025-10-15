
using Attendance.Core.Entities;
namespace Attendance.Application.Interfaces
{
    public interface ISessionService
    {
        Task<AttendanceSession> StartSessionAsync(int instructorId, int durationMinutes);
        Task<bool> EndSessionAsync(int sessionId);
        Task<AttendanceSession?> GetActiveSessionAsync();
        Task<IEnumerable<AttendanceSession>> GetAllSessionsAsync();
    }
}
