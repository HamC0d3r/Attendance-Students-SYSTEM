using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Interfaces;
using System.Threading.Tasks;

namespace Attendance.Application.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly IDeviceRepository _repo;
        public DeviceService(IDeviceRepository repo) { _repo = repo; }

        public async Task BindDeviceForStudentAsync(int studentId, string fingerprint)
            => await _repo.BindDeviceAsync(studentId, fingerprint, requireApproval: true);

        public async Task ApproveDeviceBindingAsync(int deviceBindingId)
            => await _repo.ApproveDeviceAsync(deviceBindingId);

        public async Task<bool> VerifyDeviceForStudentAsync(int studentId, string fingerprint)
            => await _repo.VerifyDeviceAsync(studentId, fingerprint);
    }
}
