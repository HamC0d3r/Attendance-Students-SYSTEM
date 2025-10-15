

namespace Attendance.Core.Entities
{
    public class AttendanceSession
    {
        public int AttendanceSessionId { get; set; }
        public string Title { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int DurationMinutes { get; set; } // optional: if teacher sets duration instead of explicit EndTime
        public bool IsActive { get; set; }
        public int InstructorId { get; set; }


        // Navigation
        public Instructor Instructor { get; set; }
        public ICollection<AttendanceRecord> AttendanceRecords { get; set; }
    }
}
