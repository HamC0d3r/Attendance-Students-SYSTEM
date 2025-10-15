

namespace Attendance.Core.Entities
{
    public class Student
    {
        public int StudentId { get; set; } // PK
        public string StudentNumber { get; set; } // e.g. S0001 (unique identifier used as StudentID in UI)
        public string FullName { get; set; }
        public string Email { get; set; }


        // Navigation
        public DeviceBinding DeviceBinding { get; set; }
        public ICollection<AttendanceRecord> AttendanceRecords { get; set; }
    }
}
