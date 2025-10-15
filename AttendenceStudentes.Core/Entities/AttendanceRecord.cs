

namespace Attendance.Core.Entities
{
    public class AttendanceRecord
    {
        public int AttendanceRecordId { get; set; }
        public int AttendanceSessionId { get; set; }
        public int StudentId { get; set; }
        public string DeviceFingerprint { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsPresent { get; set; } = true;


        // Navigation
        public AttendanceSession AttendanceSession { get; set; }
        public Student Student { get; set; }
    }
}
