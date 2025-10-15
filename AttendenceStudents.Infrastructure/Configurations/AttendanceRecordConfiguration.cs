using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Attendance.Core.Entities;

namespace Attendance.Infrastructure.Configurations
{
    public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
    {
        public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
        {
            builder.HasKey(a => a.AttendanceRecordId);
            builder.Property(a => a.DeviceFingerprint).HasMaxLength(1000);
            builder.Property(a => a.Timestamp).IsRequired();
        }
    }
}
