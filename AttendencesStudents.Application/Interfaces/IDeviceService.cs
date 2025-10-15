

namespace Attendance.Application.Interfaces
{
    public interface IDeviceService
    {
        Task BindDeviceForStudentAsync(int studentId, string fingerprint);
        Task ApproveDeviceBindingAsync(int deviceBindingId);
        Task<bool> VerifyDeviceForStudentAsync(int studentId, string fingerprint);
    }
}
