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
    public class AttendanceSessionConfiguration : IEntityTypeConfiguration<AttendanceSession>
    {
        public void Configure(EntityTypeBuilder<AttendanceSession> builder)
        {
            builder.HasKey(s => s.AttendanceSessionId);
            builder.Property(s => s.Title).HasMaxLength(200);
            builder.Property(s => s.DurationMinutes);


            builder.HasMany(s => s.AttendanceRecords)
            .WithOne(ar => ar.AttendanceSession)
            .HasForeignKey(ar => ar.AttendanceSessionId);


            builder.HasOne(s => s.Instructor)
            .WithMany(i => i.Sessions)
            .HasForeignKey(s => s.InstructorId);
        }
    }
}
