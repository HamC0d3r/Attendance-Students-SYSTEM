

namespace Attendance.Core.Entities
{
    public class DeviceBinding
    {
        public int DeviceBindingId { get; set; }
        public int StudentId { get; set; }
        public string DeviceFingerprint { get; set; }
        public DateTime BoundAt { get; set; }
        public bool IsActive { get; set; } = true;


        // Navigation
        public Student Student { get; set; }
    }
}
