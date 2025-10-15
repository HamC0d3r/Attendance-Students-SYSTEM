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
    public class DeviceBindingConfiguration : IEntityTypeConfiguration<DeviceBinding>
    {
        public void Configure(EntityTypeBuilder<DeviceBinding> builder)
        {
            builder.HasKey(d => d.DeviceBindingId);
            builder.Property(d => d.DeviceFingerprint).IsRequired().HasMaxLength(1000);
            builder.Property(d => d.BoundAt).IsRequired();
            object value = builder.Property(d => d.IsActive);
        }
    }
}
