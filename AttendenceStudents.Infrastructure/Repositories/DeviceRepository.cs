using Attendance.Infrastructure.Interfaces;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Attendance.Infrastructure.Repositories
{
    public class DeviceRepository : Repository<DeviceBinding>, IDeviceRepository
    {
        public DeviceRepository(AppDbContext db) : base(db) { }

        public async Task<DeviceBinding?> GetByStudentIdAsync(int studentId)
            => await _set.FirstOrDefaultAsync(d => d.StudentId == studentId);

        public async Task<bool> VerifyDeviceAsync(int studentId, string fingerprint)
        {
            var d = await GetByStudentIdAsync(studentId);
            return d != null && d.IsActive && d.DeviceFingerprint == fingerprint;
        }

        public async Task BindDeviceAsync(int studentId, string fingerprint, bool requireApproval = true)
        {
            var d = await GetByStudentIdAsync(studentId);
            if (d != null)
            {
                d.DeviceFingerprint = fingerprint;
                d.BoundAt = System.DateTime.UtcNow;
                d.IsActive = !requireApproval;
                Update(d);
            }
            else
            {
                await AddAsync(new DeviceBinding
                {
                    StudentId = studentId,
                    DeviceFingerprint = fingerprint,
                    BoundAt = System.DateTime.UtcNow,
                    IsActive = !requireApproval
                });
            }
            await SaveChangesAsync();
        }

        public async Task ApproveDeviceAsync(int deviceBindingId)
        {
            var d = await GetByIdAsync(deviceBindingId);
            if (d == null) return;
            d.IsActive = true;
            Update(d);
            await SaveChangesAsync();
        }
    }
}


