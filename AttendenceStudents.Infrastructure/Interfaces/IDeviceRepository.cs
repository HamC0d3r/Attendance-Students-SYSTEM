using Attendance.Core.Entities;

namespace Attendance.Infrastructure.Interfaces
{
    public interface IDeviceRepository : IRepository<DeviceBinding>
    {
        Task<DeviceBinding?> GetByStudentIdAsync(int studentId);
        Task<bool> VerifyDeviceAsync(int studentId, string fingerprint);
        Task BindDeviceAsync(int studentId, string fingerprint, bool requireApproval = true);
        Task ApproveDeviceAsync(int deviceBindingId);
    }
}
