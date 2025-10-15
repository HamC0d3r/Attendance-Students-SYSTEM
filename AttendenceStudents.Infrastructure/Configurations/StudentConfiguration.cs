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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.StudentId);
            builder.Property(s => s.StudentNumber).IsRequired().HasMaxLength(20);
            builder.HasIndex(s => s.StudentNumber).IsUnique();
            builder.Property(s => s.FullName).IsRequired().HasMaxLength(200);
            builder.Property(s => s.Email).HasMaxLength(200);


            builder.HasOne(s => s.DeviceBinding)
            .WithOne(d => d.Student)
            .HasForeignKey<DeviceBinding>(d => d.StudentId)
            .OnDelete(DeleteBehavior.Cascade);


            builder.HasMany(s => s.AttendanceRecords)
            .WithOne(ar => ar.Student)
            .HasForeignKey(ar => ar.StudentId);
        }
    }
}
