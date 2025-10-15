using Attendance.Core.Entities;
using Attendance.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;

namespace Attendance.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        public DbSet<Student> Students { get; set; }
        public DbSet<DeviceBinding> DeviceBindings { get; set; }
        public DbSet<AttendanceSession> AttendanceSessions { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfiguration(new DeviceBindingConfiguration());
            modelBuilder.ApplyConfiguration(new AttendanceSessionConfiguration());
            modelBuilder.ApplyConfiguration(new AttendanceRecordConfiguration());
            modelBuilder.ApplyConfiguration(new InstructorConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
