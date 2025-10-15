

namespace Attendance.Core.Entities
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; } // store hashed password
        public string FullName { get; set; }


        public ICollection<AttendanceSession> Sessions { get; set; }
    }
}
