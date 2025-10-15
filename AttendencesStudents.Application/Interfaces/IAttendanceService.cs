

namespace Attendance.Application.Interfaces
{
    public interface IAttendanceService
    {             
        public Task<string> RecordAttendanceAsync(string studentNumber, string deviceFingerprint);
        public Task<IEnumerable<object>> GetAttendanceListAsync(int? sessionId, string? studentNumber, DateTime? from, DateTime? to);
        
    }
}
