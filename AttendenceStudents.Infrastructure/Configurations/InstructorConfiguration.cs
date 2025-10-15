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
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.InstructorId);
            builder.Property(i => i.Username).IsRequired().HasMaxLength(100);
            builder.HasIndex(i => i.Username).IsUnique();
            builder.Property(i => i.PasswordHash).IsRequired();
        }
    }
}
